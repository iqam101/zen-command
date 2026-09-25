# ============================================================================
# ZEN COMMAND - Production USB Build & Package Script
# ============================================================================

$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptDir

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "         BUILDING ZEN COMMAND (PORTABLE USB EDITION)        " -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

# 1. Locate MSBuild
$msbuild = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"
if (-not (Test-Path $msbuild)) {
    $msbuild = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe"
}
if (-not (Test-Path $msbuild)) {
    Write-Error "MSBuild.exe was not found in standard .NET Framework directories."
    exit 1
}

Write-Host "Compiling ZenCommand with MSBuild: $msbuild..." -ForegroundColor Yellow
& $msbuild "ZenCommand.csproj" /p:Configuration=Release /v:minimal

if ($LASTEXITCODE -ne 0) {
    Write-Error "Compilation failed with exit code $LASTEXITCODE."
    exit 1
}

# 2. Prepare USB Distribution Folder
$distDir = Join-Path $scriptDir "ZenCommand_USB_Package"
if (-not (Test-Path $distDir)) {
    New-Item -ItemType Directory -Path $distDir | Out-Null
}
foreach ($sub in @("scripts", "config", "logs", "installers")) {
    $p = Join-Path $distDir $sub
    if (-not (Test-Path $p)) { New-Item -ItemType Directory -Path $p | Out-Null }
}

# 3. Copy Executable safely
$targetExe = Join-Path $distDir "ZenCommand.exe"
$sourceExe = Join-Path $scriptDir "bin\Release\ZenCommand.exe"

try {
    Copy-Item $sourceExe $targetExe -Force
} catch {
    # If locked, rename old one and copy new one
    $oldExe = Join-Path $distDir "ZenCommand.exe.old"
    Remove-Item $oldExe -Force -ErrorAction SilentlyContinue
    Rename-Item $targetExe "ZenCommand.exe.old" -Force -ErrorAction SilentlyContinue
    Copy-Item $sourceExe $targetExe -Force
}

Copy-Item (Join-Path $scriptDir "Run_As_Admin.bat") $distDir -Force

# Copy Scripts
Get-ChildItem (Join-Path $scriptDir "scripts") | Copy-Item -Destination (Join-Path $distDir "scripts") -Force -Recurse

# Copy Config
if (Test-Path (Join-Path $scriptDir "config\custom_buttons.json")) {
    Copy-Item (Join-Path $scriptDir "config\custom_buttons.json") (Join-Path $distDir "config") -Force
} else {
    "[]" | Out-File -FilePath (Join-Path $distDir "config\custom_buttons.json") -Encoding UTF8
}

# Copy Readmes & Guides
Copy-Item (Join-Path $scriptDir "logs\README.txt") (Join-Path $distDir "logs") -Force
Copy-Item (Join-Path $scriptDir "installers\README.txt") (Join-Path $distDir "installers") -Force
if (Test-Path (Join-Path $scriptDir "README.md")) {
    Copy-Item (Join-Path $scriptDir "README.md") $distDir -Force
}

Write-Host ""
Write-Host "[SUCCESS] Zen Command USB Package built successfully!" -ForegroundColor Green
Write-Host "Package directory: $distDir" -ForegroundColor Cyan
Write-Host "Simply copy the contents of 'ZenCommand_USB_Package' directly onto your USB flash drive." -ForegroundColor Yellow
Write-Host "============================================================" -ForegroundColor Cyan
