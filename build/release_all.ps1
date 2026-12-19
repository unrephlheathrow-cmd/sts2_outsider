param(
    [string]$BundleVersion = "",
    [string[]]$Mods = @("ShoreMagician", "LoneSwordKnight", "SpearGuard"),
    [switch]$RunTests,
    [switch]$SkipGodotImport,
    [switch]$DeployToMods
)
$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path $PSScriptRoot -Parent
Set-Location $RepoRoot

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source
if (-not $dotnet -or -not (Test-Path (Join-Path (Split-Path $dotnet) "sdk"))) {
    $localDotnet = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet\dotnet.exe"
    if (Test-Path $localDotnet) {
        $dotnet = $localDotnet
        $env:DOTNET_ROOT = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet"
    }
}
if (-not $dotnet -or -not (Test-Path $dotnet)) { throw "dotnet SDK not found." }

Add-Type -AssemblyName System.IO.Compression.FileSystem

$distRoot = Join-Path $RepoRoot "dist"
New-Item -ItemType Directory -Path $distRoot -Force | Out-Null

$builtMods = @()
$generatedZips = @()

foreach ($mod in $Mods) {
    $modDir = Join-Path $RepoRoot $mod
    $csproj = Join-Path $modDir "$mod.csproj"
    $manifestPath = Join-Path $modDir "$mod.json"

    if (-not (Test-Path $modDir -PathType Container)) { throw "Mod directory not found: $modDir" }
    if (-not (Test-Path $csproj -PathType Leaf)) { throw "Project file not found: $csproj" }
    if (-not (Test-Path $manifestPath -PathType Leaf)) { throw "Manifest file not found: $manifestPath" }

    $manifest = [System.IO.File]::ReadAllText($manifestPath, [System.Text.Encoding]::UTF8) | ConvertFrom-Json
    $modId = [string]$manifest.id
    $version = [string]$manifest.version
    if ([string]::IsNullOrWhiteSpace($modId)) { throw "Missing 'id' in $manifestPath" }
    if ([string]::IsNullOrWhiteSpace($version)) { throw "Missing 'version' in $manifestPath" }

    if ($RunTests) {
        $testScript = Join-Path $modDir "build\test.ps1"
        if (-not (Test-Path $testScript -PathType Leaf)) { throw "Test script not found: $testScript" }
        Write-Host "=== Running tests for $modId ===" -ForegroundColor Cyan
        & powershell -ExecutionPolicy Bypass -File $testScript
        if ($LASTEXITCODE -ne 0) { throw "Tests failed for $modId; aborting release build." }
    }

    $pkgName = "${modId}_v${version}"
    $stageDir = Join-Path $distRoot $pkgName
    $stageModDir = Join-Path $stageDir $modId
    $zipPath = Join-Path $distRoot "$pkgName.zip"

    if (Test-Path $stageDir) { Remove-Item $stageDir -Recurse -Force }
    if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
    New-Item -ItemType Directory -Path $stageModDir -Force | Out-Null

    $stageModsPath = ($stageDir -replace '\\', '/').TrimEnd('/') + '/'
    $publishArgs = @("publish", $csproj, "-c", "Release", "--nologo", "-p:ModsPath=$stageModsPath")
    if ($SkipGodotImport) {
        $publishArgs += "-p:SkipGodotImport=true"
    }

    Write-Host "=== Publishing $modId v$version (Release) ===" -ForegroundColor Cyan
    & $dotnet @publishArgs
    if ($LASTEXITCODE -ne 0) { throw "Release publish failed for $modId." }

    $stalePdb = Join-Path $stageModDir "$modId.pdb"
    if (Test-Path $stalePdb) { Remove-Item $stalePdb -Force }

    $requiredFiles = @("$modId.dll", "$modId.pck", "$modId.json")
    foreach ($f in $requiredFiles) {
        $p = Join-Path $stageModDir $f
        if (-not (Test-Path $p -PathType Leaf)) { throw "Missing built file: $p" }
    }

    $dllBytes = [System.IO.File]::ReadAllBytes((Join-Path $stageModDir "$modId.dll"))
    $dllAscii = [System.Text.Encoding]::ASCII.GetString($dllBytes)
    if ($dllAscii.Contains("TestMainFile") -or $dllAscii.Contains("CardTestRunner")) {
        throw "Release DLL for $modId unexpectedly contains test harness code!"
    }

    foreach ($f in $requiredFiles) {
        $dst = Join-Path $stageModDir $f
        $hDst = (Get-FileHash $dst -Algorithm SHA256).Hash
        Write-Host ("  [OK] {0,-24} {1,9} bytes  SHA256={2}" -f $f, (Get-Item $dst).Length, $hDst.Substring(0, 12)) -ForegroundColor DarkGreen
    }

    [System.IO.Compression.ZipFile]::CreateFromDirectory($stageDir, $zipPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)
    $generatedZips += $zipPath

    $builtMods += [PSCustomObject]@{
        Id          = $modId
        Version     = $version
        StageModDir = $stageModDir
        ModDir      = $modDir
        ZipPath     = $zipPath
    }
}

if ($builtMods.Count -gt 1) {
    $resolvedBundleVer = $BundleVersion
    if ([string]::IsNullOrWhiteSpace($resolvedBundleVer)) {
        $uniqueVersions = @($builtMods | Select-Object -ExpandProperty Version -Unique)
        if ($uniqueVersions.Count -eq 1) {
            $resolvedBundleVer = $uniqueVersions[0]
        } else {
            $resolvedBundleVer = Get-Date -Format "yyyy.MM.dd"
        }
    }

    $bundleName = "Outsider_AllInOne_v${resolvedBundleVer}"
    $bundleStage = Join-Path $distRoot $bundleName
    $bundleZip = Join-Path $distRoot "$bundleName.zip"

    if (Test-Path $bundleStage) { Remove-Item $bundleStage -Recurse -Force }
    if (Test-Path $bundleZip) { Remove-Item $bundleZip -Force }
    New-Item -ItemType Directory -Path $bundleStage -Force | Out-Null

    Write-Host "=== Packaging $bundleName ===" -ForegroundColor Cyan
    foreach ($b in $builtMods) {
        $destModDir = Join-Path $bundleStage $b.Id
        Copy-Item -Path $b.StageModDir -Destination $destModDir -Recurse -Force
    }

    $readmeSrc = Join-Path $RepoRoot "README.md"
    if (Test-Path $readmeSrc -PathType Leaf) {
        Copy-Item -Path $readmeSrc -Destination (Join-Path $bundleStage "README.md") -Force
    }

    [System.IO.Compression.ZipFile]::CreateFromDirectory($bundleStage, $bundleZip, [System.IO.Compression.CompressionLevel]::Optimal, $false)
    $generatedZips += $bundleZip
}

if ($DeployToMods -and $builtMods.Count -gt 0) {
    $localPropsPath = Join-Path $builtMods[0].ModDir "local.props"
    if (-not (Test-Path $localPropsPath -PathType Leaf)) { throw "local.props not found: $localPropsPath" }
    $propsXml = [xml](Get-Content $localPropsPath -Raw)
    $sts2Path = [string]$propsXml.Project.PropertyGroup.Sts2Path
    if ([string]::IsNullOrWhiteSpace($sts2Path)) { throw "Sts2Path not set in $localPropsPath" }

    $gameModsDir = Join-Path $sts2Path "mods"
    New-Item -ItemType Directory -Path $gameModsDir -Force | Out-Null

    Write-Host "=== Deploying Release builds to $gameModsDir ===" -ForegroundColor Cyan
    foreach ($b in $builtMods) {
        $targetModDir = Join-Path $gameModsDir $b.Id
        if (Test-Path $targetModDir) { Remove-Item $targetModDir -Recurse -Force }
        Copy-Item -Path $b.StageModDir -Destination $targetModDir -Recurse -Force
        Write-Host ("  [DEPLOYED] {0} -> {1}" -f $b.Id, $targetModDir) -ForegroundColor DarkGreen
    }
}

Write-Host ""
Write-Host "=== Release Package Summary ===" -ForegroundColor Green
$summary = foreach ($z in $generatedZips) {
    $item = Get-Item $z
    [PSCustomObject]@{
        Package = $item.Name
        SizeKB  = [math]::Round($item.Length / 1KB, 1)
        SizeMB  = [math]::Round($item.Length / 1MB, 2)
        Path    = $item.FullName
    }
}
$summary | Format-Table -AutoSize
