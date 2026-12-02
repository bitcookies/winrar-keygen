param([switch]$Archive)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$exe = Join-Path $repoRoot 'bin/x64-Release/winrar-keygen.exe'
$checksumFile = "$exe.sha256"
if (-not (Test-Path -LiteralPath $exe -PathType Leaf)) {
    throw 'Missing committed keygen binary.'
}
$expected = (Get-Content -LiteralPath $checksumFile -Raw).Trim()
if ($expected -notmatch '^[0-9a-fA-F]{64}$') {
    throw 'Invalid keygen SHA-256 manifest.'
}
$actual = (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash
if ($actual -ne $expected) {
    throw 'Committed keygen binary integrity check failed.'
}
if ($env:KEY_ENCODING -notin @('ascii', 'ansi', 'utf8')) {
    throw 'Encoding must be ascii, ansi or utf8.'
}
if ($Archive -and [string]::IsNullOrEmpty($env:ZIP_PWD)) {
    throw 'An archive password is required.'
}
if ($Archive -and $env:ZIP_PWD -match '[\r\n]') {
    throw 'An archive password must be a single line.'
}

# Environment values remain native arguments; never interpolate them into code.
& $exe "$env:KEY_USERNAME" "$env:KEY_LICENSE_NAME" -e "$env:KEY_ENCODING"
if ($LASTEXITCODE -ne 0) { throw 'Key generation failed.' }
if ($Archive) {
    # 7-Zip parses quotes itself on Windows. Use its password prompts instead
    # of command-line escaping, and provide creation plus confirmation input.
    $OutputEncoding = [System.Text.UTF8Encoding]::new($false)
    @($env:ZIP_PWD, $env:ZIP_PWD) | & 7z a rarreg.7z rarreg.key -p -sccUTF-8
    if ($LASTEXITCODE -ne 0) { throw 'License archive creation failed.' }
}
