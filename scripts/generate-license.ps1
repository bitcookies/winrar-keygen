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

# Environment values remain native arguments; never interpolate them into code.
& $exe "$env:KEY_USERNAME" "$env:KEY_LICENSE_NAME" -e "$env:KEY_ENCODING"
if ($LASTEXITCODE -ne 0) { throw 'Key generation failed.' }
if ($Archive) {
    & 7z a rarreg.7z rarreg.key "-p$env:ZIP_PWD"
    if ($LASTEXITCODE -ne 0) { throw 'License archive creation failed.' }
}
