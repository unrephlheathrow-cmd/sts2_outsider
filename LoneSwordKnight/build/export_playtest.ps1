param(
    [switch]$RunTests
)
$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path $PSScriptRoot -Parent
Set-Location $ProjectRoot

$manifest = [System.IO.File]::ReadAllText((Join-Path $ProjectRoot "LoneSwordKnight.json"), [System.Text.Encoding]::UTF8) | ConvertFrom-Json
$modId = $manifest.id
$version = $manifest.version

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source
if (-not $dotnet -or -not (Test-Path (Join-Path (Split-Path $dotnet) "sdk"))) {
    $localDotnet = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet\dotnet.exe"
    if (Test-Path $localDotnet) {
        $dotnet = $localDotnet
        $env:DOTNET_ROOT = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet"
    }
}
if (-not $dotnet -or -not (Test-Path $dotnet)) { throw "dotnet SDK not found." }

if ($RunTests) {
    Write-Host "=== Step 1: Running headless test suite (ExportDebug) ===" -ForegroundColor Cyan
    & powershell -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot "test.ps1")
    if ($LASTEXITCODE -ne 0) { throw "Tests failed; aborting playtest export." }
}

$distRoot = Join-Path $ProjectRoot "dist"
$pkgName = "${modId}_v${version}_playtest"
$stageDir = Join-Path $distRoot $pkgName
$stageModDir = Join-Path $stageDir $modId
$zipPath = Join-Path $distRoot "$pkgName.zip"

if (Test-Path $stageDir) { Remove-Item $stageDir -Recurse -Force }
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
New-Item -ItemType Directory -Path $stageModDir -Force | Out-Null

# Publish Release directly into the staging folder so a running game does not lock the build
$stageModsPath = ($stageDir -replace '\\', '/').TrimEnd('/') + '/'
Write-Host "=== Publishing $modId v$version (Release, Tests excluded) ===" -ForegroundColor Cyan
& $dotnet publish "LoneSwordKnight.csproj" -c Release --nologo "-p:ModsPath=$stageModsPath"
if ($LASTEXITCODE -ne 0) { throw "Release publish failed." }

# Remove any leftover debug symbols if present
$stalePdb = Join-Path $stageModDir "$modId.pdb"
if (Test-Path $stalePdb) { Remove-Item $stalePdb -Force }

$requiredFiles = @("$modId.dll", "$modId.pck", "$modId.json")
foreach ($f in $requiredFiles) {
    $p = Join-Path $stageModDir $f
    if (-not (Test-Path $p)) { throw "Missing built file: $p" }
}

# Verify Release DLL does not contain test harness types
$dllBytes = [System.IO.File]::ReadAllBytes((Join-Path $stageModDir "$modId.dll"))
$dllAscii = [System.Text.Encoding]::ASCII.GetString($dllBytes)
if ($dllAscii.Contains("TestMainFile") -or $dllAscii.Contains("CardTestRunner")) {
    throw "Release DLL unexpectedly contains test harness code!"
}

foreach ($f in $requiredFiles) {
    $dst = Join-Path $stageModDir $f
    $hDst = (Get-FileHash $dst -Algorithm SHA256).Hash
    Write-Host ("  [OK] {0,-24} {1,9} bytes  SHA256={2}" -f $f, (Get-Item $dst).Length, $hDst.Substring(0, 12)) -ForegroundColor DarkGreen
}

$guideSrc = Join-Path (Split-Path $ProjectRoot -Parent) "docs\LoneSwordKnight\PLAYTEST_GUIDE.txt"
if (Test-Path $guideSrc) {
    $guideName = [System.Text.Encoding]::UTF8.GetString([Convert]::FromBase64String("5a6J6KOF5LiO5rWL6K+V6K+05piOLnR4dA==")) # 安装与测试说明.txt
    Copy-Item $guideSrc (Join-Path $stageDir $guideName) -Force
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($stageDir, $zipPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)

$zipSize = (Get-Item $zipPath).Length
Write-Host ""
Write-Host "Export complete: $zipPath ($zipSize bytes)" -ForegroundColor Green
Write-Host "Staged folder:   $stageDir" -ForegroundColor Green
