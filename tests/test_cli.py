import argparse
import json
from pathlib import Path
import subprocess
import tempfile
import unittest
import zlib


BINARY = None
FIXTURES = json.loads(Path(__file__).with_name("fixtures.json").read_text(encoding="utf-8"))


class CliTests(unittest.TestCase):
    def setUp(self):
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.cwd = Path(self.directory.name)

    def run_cli(self, *args, success=True):
        result = subprocess.run([str(BINARY), *args], cwd=self.cwd,
                                capture_output=True, timeout=30)
        if success:
            self.assertEqual(result.returncode, 0, result.stderr.decode("utf-8", "replace"))
        else:
            self.assertNotEqual(result.returncode, 0)
        return result

    def check_record(self, raw, user, license_name):
        self.assertFalse(raw.startswith(b"\xef\xbb\xbf"))
        lines = raw.decode("utf-8").splitlines()
        self.assertEqual(len(lines), 11)
        self.assertEqual(lines[:3], ["RAR registration data", user, license_name])
        self.assertRegex(lines[3], r"^UID=[0-9a-f]{20}$")
        for line in lines[4:]:
            self.assertRegex(line, r"^[0-9a-f]{54}$")
        data = "".join(lines[4:])
        self.assertEqual(len(data), 378)
        self.assertTrue(data.startswith("6412212250"))
        lengths = (64, 122, 122, 50)
        offset = 10
        items = []
        for length in lengths:
            items.append(data[offset:offset + length])
            offset += length
        checksum = data[offset:]
        self.assertRegex(checksum, r"^\d{10}$")
        crc_input = (license_name + user + "".join(items)).encode("utf-8")
        self.assertEqual(int(checksum), (~zlib.crc32(crc_input)) & 0xffffffff)
        return {"uid": lines[3][4:], "item0": items[0], "item3": items[3]}

    def test_help_and_version(self):
        self.assertIn(b"Usage:", self.run_cli("--help").stdout)
        self.assertIn(b"Usage:", self.run_cli().stdout)
        self.assertIn(b"winrar-keygen v4.3.1", self.run_cli("--version").stdout)
        self.assertEqual(list(self.cwd.iterdir()), [])

    def test_known_fields(self):
        for fixture in FIXTURES:
            with self.subTest(user=fixture["user"]):
                result = self.run_cli(fixture["input_user"], fixture["input_license"],
                                      "-t", "-e", fixture["encoding"])
                fields = self.check_record(result.stdout, fixture["user"], fixture["license"])
                self.assertEqual(fields, {key: fixture[key] for key in fields})
        self.assertEqual(list(self.cwd.iterdir()), [])

    def test_utf8_prefix_is_not_duplicated(self):
        result = self.run_cli("utf8:测试用户", "utf8:个人使用", "-t")
        self.check_record(result.stdout, "utf8:测试用户", "utf8:个人使用")

    def test_randomized_signatures(self):
        records = [self.run_cli("Github", "Single PC usage license", "-t").stdout
                   for _ in range(8)]
        self.assertEqual(len(set(records)), len(records), "unexpected repeated registration data")
        fields = [self.check_record(raw, "Github", "Single PC usage license") for raw in records]
        self.assertTrue(all(value == fields[0] for value in fields))

    def test_default_and_custom_file_output(self):
        self.run_cli("Github", "Single PC usage license")
        raw = (self.cwd / "rarreg.key").read_bytes()
        self.check_record(raw, "Github", "Single PC usage license")
        self.assertEqual(raw.count(b"\r\n"), 11)
        destination = self.cwd / "输出 with spaces.key"
        self.run_cli("测试用户", "个人使用", "-o", str(destination))
        self.check_record(destination.read_bytes(), "utf8:测试用户", "utf8:个人使用")

    def test_ansi_ascii_input(self):
        self.check_record(self.run_cli("Github", "License", "-t", "-e", "ansi").stdout,
                          "Github", "License")

    def test_literal_shell_characters(self):
        user = 'Name "quoted" `tick` $(Write-Output INJECTED) & space'
        license_name = 'License $(1+1) "quoted"'
        self.check_record(self.run_cli(user, license_name, "-t").stdout, user, license_name)

    def test_invalid_inputs(self):
        cases = [("only-one",), ("user", "license", "--unknown"),
                 ("user", "license", "-e"), ("user", "license", "-e", "invalid"),
                 ("", "license"), ("user", ""), ("x" * 201, "license"),
                 ("user", "x" * 201), ("测试", "License", "-e", "ascii"),
                 ("User", "测试", "-e", "ascii")]
        for args in cases:
            with self.subTest(args=args):
                self.run_cli(*args, success=False)
        self.assertEqual(list(self.cwd.iterdir()), [])

    def test_unwritable_output(self):
        self.run_cli("user", "license", "-o", str(self.cwd / "missing" / "out.key"), success=False)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--binary", type=Path, required=True)
    options, remaining = parser.parse_known_args()
    BINARY = options.binary.resolve(strict=True)
    unittest.main(argv=[__file__, *remaining])
