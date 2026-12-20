# GamePad Studio — native Windows build
# Run on a Windows 10/11 x64 machine with .NET 8 SDK and (optional) Inno Setup 6.
#
#   powershell -ExecutionPolicy Bypass -File build-installer.ps1
#
# Outputs:
#   dist\publish\        self-contained EXE (single folder, ready to run)
#   dist\installer\      GamePadStudio-Setup.exe (requires Inno Setup 6)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$solution = Join-Path $root "GamePadStudio.sln"
$publishDir = Join-Path $root "dist\publish"
$driversDir = Join-Path $root "dist\drivers"

Write-Host "== GamePad Studio native build ==" -ForegroundColor Cyan

# 1. Restore + publish (self-contained, trimmed, single folder)
Write-Host "Publishing app..." -ForegroundColor Yellow
dotnet publish $solution `
  -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=false -p:PublishTrimmed=false `
  -o $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

# 2. Download official signed driver installers (skipped if already present)
New-Item -ItemType Directory -Force -Path $driversDir | Out-Null
$vigem = Join-Path $driversDir "ViGEmBus_Setup.exe"
$hidhide = Join-Path $driversDir "HidHideSetup.exe"

if (-not (Test-Path $vigem)) {
    Write-Host "Downloading ViGEmBus 1.22.0 (final release - project retired Nov 2023)..." -ForegroundColor Yellow
    # Pinned to the final 1.22.0 release. ViGEmBus is retired; never use
    # unofficial mirrors. Official asset: github.com/nefarius/ViGEmBus/releases
    Invoke-WebRequest -Uri "https://github.com/nefarius/ViGEmBus/releases/download/ViGEmBus-v1.22.0/ViGEmBus_Setup.exe" -OutFile $vigem
}
if (-not (Test-Path $hidhide)) {
    Write-Host "Downloading HidHide driver (official Nefarius release)..." -ForegroundColor Yellow
    Invoke-WebRequest -Uri "https://github.com/nefarius/HidHide/releases/latest/download/HidHideSetup.exe" -OutFile $hidhide
}

# 3. Optional installer build with Inno Setup 6
$iscc = Get-Command iscc.exe -ErrorAction SilentlyContinue
$issccPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if (-not $iscc -and (Test-Path $issccPath)) { $iscc = @{ Source = $issccPath } }

if ($iscc) {
    Write-Host "Building installer..." -ForegroundColor Yellow
    & $iscc.Source (Join-Path $root "installer\GamePadStudio.iss")
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed" }
    Write-Host "Installer: dist\installer\GamePadStudio-Setup.exe" -ForegroundColor Green
} else {
    Write-Warning "Inno Setup 6 not found. App published to dist\publish — install ISCC from https://jrsoftware.org/isdl.php to build the setup EXE."
}

Write-Host "Done." -ForegroundColor Green
