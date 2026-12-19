param(
    [string]$Filter = "",
    [switch]$NoBuild,
    [int]$TimeoutMinutes = 5
)
$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path $PSScriptRoot -Parent
Set-Location $ProjectRoot

if (-not (Test-Path "local.props")) { throw "local.props not found in $ProjectRoot." }
$props = [xml](Get-Content "local.props")
$gameDir = $props.Project.PropertyGroup.Sts2Path
if ([string]::IsNullOrWhiteSpace($gameDir)) { throw "Sts2Path not set in local.props." }

$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source
if (-not $dotnet -or -not (Test-Path (Join-Path (Split-Path $dotnet) "sdk"))) {
    $localDotnet = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet\dotnet.exe"
    if (Test-Path $localDotnet) {
        $dotnet = $localDotnet
        $env:DOTNET_ROOT = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet"
    }
}

if (-not $NoBuild) {
    Write-Host "=== Building LoneSwordKnight (ExportDebug) ===" -ForegroundColor Cyan
    & $dotnet build "LoneSwordKnight.csproj" --nologo -v q -c ExportDebug | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "LoneSwordKnight build failed" }
}

$exe = Join-Path $gameDir "SlayTheSpire2.exe"
if (-not (Test-Path $exe)) { throw "Game executable not found: $exe" }

$outFile = Join-Path $env:TEMP "loneswordknight_tests.json"
Remove-Item $outFile -ErrorAction SilentlyContinue

$env:SteamAppId                 = "2868840"
$env:LONESWORDKNIGHT_RUN_TESTS   = "1"
$env:LONESWORDKNIGHT_TEST_FILTER = $Filter
$env:LONESWORDKNIGHT_TEST_OUTPUT = $outFile
try {
    Write-Host "=== Launching Slay the Spire 2 headlessly (LoneSwordKnight tests, filter: '$Filter') ===" -ForegroundColor Cyan
    $proc = Start-Process -FilePath $exe -ArgumentList "--headless", "--audio-driver", "Dummy" -WorkingDirectory (Split-Path $exe) -PassThru
    if (-not $proc.WaitForExit($TimeoutMinutes * 60 * 1000)) {
        $proc.Kill()
        throw "Timed out after $TimeoutMinutes minutes; killed the game."
    }
}
finally {
    Remove-Item Env:SteamAppId, Env:LONESWORDKNIGHT_RUN_TESTS, Env:LONESWORDKNIGHT_TEST_FILTER, Env:LONESWORDKNIGHT_TEST_OUTPUT -ErrorAction SilentlyContinue
}

if (-not (Test-Path $outFile)) {
    $log = Join-Path $env:APPDATA "SlayTheSpire2\logs\godot.log"
    throw "No result file written (game exit code $($proc.ExitCode)). Check $log"
}

$result = Get-Content $outFile -Raw | ConvertFrom-Json
Write-Host ""
Write-Host ("[LoneSwordKnight] Seed {0}  |  {1:n1}s  |  {2} passed, {3} failed" -f `
    $result.Seed, ([TimeSpan]$result.Duration).TotalSeconds, $result.Passed.Count, $result.Failed.Count) `
    -ForegroundColor $(if ($result.Failed.Count -eq 0) { "Green" } else { "Red" })
foreach ($p in $result.Passed) { Write-Host "  PASS  $p" -ForegroundColor DarkGreen }
foreach ($f in $result.Failed) {
    Write-Host "  FAIL  $($f.Name)" -ForegroundColor Red
    Write-Host "        $($f.Message)"
}
Write-Host ""
Write-Host "Full JSON: $outFile"
exit $(if ($result.Failed.Count -eq 0) { 0 } else { 1 })
