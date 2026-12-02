import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest


ROOT = Path(__file__).resolve().parents[1]
PWSH = shutil.which("pwsh")


@unittest.skipUnless(PWSH, "PowerShell 7 is required for workflow tests")
class WorkflowTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name)
        (self.root / "scripts").mkdir()
        (self.root / "bin/x64-Release").mkdir(parents=True)
        for relative in ("scripts/generate-license.ps1", "bin/x64-Release/winrar-keygen.exe",
                         "bin/x64-Release/winrar-keygen.exe.sha256"):
            shutil.copy2(ROOT / relative, self.root / relative)
        self.env = os.environ | {
            "KEY_USERNAME": 'User "quoted" `tick` $(Write-Output INJECTED) & space',
            "KEY_LICENSE_NAME": 'License "quoted" $(1+1)', "KEY_ENCODING": "utf8",
            "ZIP_PWD": 'p a"ss`word$(Write-Output INJECTED)', "TEST_ZIP_EXIT": "0",
        }

    def run_script(self, archive=False, success=True, fake_zip=False):
        runner = self.root / "runner.ps1"
        prefix = ""
        if fake_zip:
            prefix = """function global:7z {
    $input | ConvertTo-Json -Compress | Set-Content -LiteralPath zip-input.json
    $args | ConvertTo-Json -Compress | Set-Content -LiteralPath zip-args.json
    $global:LASTEXITCODE = [int]$env:TEST_ZIP_EXIT
    if ($global:LASTEXITCODE -eq 0) { Set-Content -LiteralPath rarreg.7z -Value fake }
}
"""
        runner.write_text(prefix + "& ./scripts/generate-license.ps1" +
                          (" -Archive" if archive else "") + "\n", encoding="utf-8")
        result = subprocess.run([PWSH, "-NoProfile", "-File", str(runner)],
                                cwd=self.root, env=self.env, capture_output=True, timeout=30)
        if success:
            self.assertEqual(result.returncode, 0, result.stderr.decode("utf-8", "replace"))
        else:
            self.assertNotEqual(result.returncode, 0)
        return result

    def test_literal_inputs(self):
        self.run_script()
        lines = (self.root / "rarreg.key").read_text(encoding="utf-8").splitlines()
        self.assertEqual(lines[1:3], [self.env["KEY_USERNAME"], self.env["KEY_LICENSE_NAME"]])

    def test_password_argument(self):
        self.run_script(archive=True, fake_zip=True)
        args = json.loads((self.root / "zip-args.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(args, ["a", "rarreg.7z", "rarreg.key", "-p", "-sccUTF-8"])
        passwords = json.loads((self.root / "zip-input.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(passwords, [self.env["ZIP_PWD"], self.env["ZIP_PWD"]])

    def test_failed_archiver(self):
        self.env["TEST_ZIP_EXIT"] = "2"
        result = self.run_script(archive=True, fake_zip=True, success=False)
        self.assertIn(b"License archive creation failed", result.stderr)
        self.assertFalse((self.root / "rarreg.7z").exists())

    def test_failed_keygen(self):
        self.env["KEY_USERNAME"] = ""
        self.run_script(archive=True, fake_zip=True, success=False)
        self.assertFalse((self.root / "zip-args.json").exists())
        self.assertFalse((self.root / "rarreg.key").exists())

    def test_invalid_encoding(self):
        self.env["KEY_ENCODING"] = "utf8; Write-Output INJECTED"
        self.run_script(success=False)
        self.assertFalse((self.root / "rarreg.key").exists())

    def test_empty_archive_password(self):
        self.env["ZIP_PWD"] = ""
        self.run_script(archive=True, fake_zip=True, success=False)
        self.assertFalse((self.root / "rarreg.key").exists())

    def test_multiline_archive_password(self):
        for password in ("first\nsecond", "first\rsecond"):
            with self.subTest(password=password):
                self.env["ZIP_PWD"] = password
                self.run_script(archive=True, fake_zip=True, success=False)
                self.assertFalse((self.root / "rarreg.key").exists())

    def test_integrity_failures(self):
        exe = self.root / "bin/x64-Release/winrar-keygen.exe"
        checksum = exe.with_suffix(".exe.sha256")
        original = exe.read_bytes()
        manifest = checksum.read_text(encoding="utf-8")
        for failure in ("tampered", "missing", "invalid-manifest", "missing-manifest"):
            with self.subTest(failure=failure):
                exe.write_bytes(original)
                checksum.write_text(manifest, encoding="utf-8")
                if failure == "tampered":
                    exe.write_bytes(original + b"\0")
                elif failure == "missing":
                    exe.unlink()
                elif failure == "invalid-manifest":
                    checksum.write_text("invalid", encoding="utf-8")
                else:
                    checksum.unlink()
                self.run_script(success=False)
                self.assertFalse((self.root / "rarreg.key").exists())

    @unittest.skipUnless(shutil.which("7z"), "7z is required for the real archive round trip")
    def test_encrypted_archive_round_trip(self):
        passwords = [self.env["ZIP_PWD"], '中文密码 "引号" \\ 路径\\', '-leading space and trailing ']
        for password in passwords:
            with self.subTest(password=password):
                archive = self.root / "rarreg.7z"
                archive.unlink(missing_ok=True)
                self.env["ZIP_PWD"] = password
                self.run_script(archive=True)
                for candidate, success in ((password, True), ("wrong password", False)):
                    result = subprocess.run(
                        [shutil.which("7z"), "t", str(archive), "-sccUTF-8"],
                        input=(candidate + "\n").encode("utf-8"), capture_output=True, timeout=30)
                    if success:
                        self.assertEqual(result.returncode, 0, result.stdout.decode("utf-8", "replace"))
                    else:
                        self.assertNotEqual(result.returncode, 0, "archive must require the correct password")


if __name__ == "__main__":
    unittest.main()
