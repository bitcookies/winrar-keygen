param(
    [Parameter(Mandatory)][ValidateSet('x64', 'Win32', 'ARM64')][string]$Platform,
    [Parameter(Mandatory)][string]$DependencyRoot,
    [switch]$CompileOnly
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$buildDir = Join-Path $repoRoot "obj/tests/$Platform"
$library = Join-Path $DependencyRoot 'lib/gmp.lib'
if (-not (Test-Path -LiteralPath $library)) {
    $library = Join-Path $DependencyRoot 'lib/mpir.lib'
}
if (-not (Test-Path -LiteralPath $library)) { throw 'GMP/MPIR library was not found.' }
$python = & python -c 'import sys; print(sys.executable)'
if ($LASTEXITCODE -ne 0) { throw 'Python 3 is required for CLI tests.' }
& cmake -S $repoRoot -B $buildDir -G 'Visual Studio 18 2026' -A $Platform `
    "-DGMP_INCLUDE_DIR=$DependencyRoot/include" "-DGMP_LIBRARY=$library" `
    "-DPython3_EXECUTABLE=$python" '-DCMAKE_VS_GLOBALS=VcpkgEnabled=false;VcpkgEnableManifest=false'
if ($LASTEXITCODE -ne 0) { throw 'Test configuration failed.' }
& cmake --build $buildDir --config Release --parallel
if ($LASTEXITCODE -ne 0) { throw 'Test build failed.' }
if (-not $CompileOnly) {
    & ctest --test-dir $buildDir -C Release --output-on-failure
    if ($LASTEXITCODE -ne 0) { throw 'CTest failed.' }
    & $python (Join-Path $repoRoot 'tests/test_cli.py') `
        --binary (Join-Path $repoRoot "bin/$Platform-Release/winrar-keygen.exe")
    if ($LASTEXITCODE -ne 0) { throw 'MSBuild CLI regression tests failed.' }
}
