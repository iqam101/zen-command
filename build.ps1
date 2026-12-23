# ============================================================================
# ZEN COMMAND - build, test and package
# Output: ZenCommand_USB_Package\  and  dist\ZenCommand_v<version>_Portable_USB.zip
# Release: commit, then  gh release create v<version> dist\ZenCommand_v<version>_Portable_USB.zip
# The app's UPDATE button installs the asset whose name ends in _Portable_USB.zip.
# ============================================================================
param([switch]$SkipTests)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
Set-Location $root

$msbuild = 'Framework64', 'Framework' | ForEach-Object { "$env:windir\Microsoft.NET\$_\v4.0.30319\MSBuild.exe" } | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $msbuild) { throw 'MSBuild.exe was not found. .NET Framework 4.8 is required.' }
& $msbuild ZenCommand.csproj /p:Configuration=Release /v:minimal /nologo
if ($LASTEXITCODE) { throw "Compilation failed with exit code $LASTEXITCODE." }

$exe = Join-Path $root 'bin\Release\ZenCommand.exe'
$version = [Reflection.AssemblyName]::GetAssemblyName($exe).Version.ToString(3)

if (-not $SkipTests) {
    $jobs = 'Test-Catalog.ps1', 'Test-Engine.ps1', 'Test-Search.ps1', 'Test-Inputs.ps1' | ForEach-Object {
        Start-Process powershell.exe -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$root\tests\$_`"" -NoNewWindow -PassThru
    }
    $handles = $jobs | ForEach-Object Handle # Without this, ExitCode is empty once a process has ended.
    $jobs | ForEach-Object { $_.WaitForExit(); if ($_.ExitCode -ne 0) { throw 'Tests failed.' } }
}

# COMMANDS.md: the full command reference
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe))
$all = $asm.GetType('ZenCommand.Services.CommandRepository')::GetPredefinedCommands()
$esc = { param($t) $t -replace '\|', '\|' -replace '\\server', '\\\server' -replace '<', '&lt;' }
$md = New-Object Text.StringBuilder
[void]$md.AppendLine("# Zen Command v$version - Command Reference`r`n`r`n$($all.Count) commands. **Flags:** ``admin`` needs administrator rights, ``changes`` modifies something, ``caution`` can interrupt work and asks before it runs.")
$names = @{ L1 = 'L1 - Helpdesk'; L2 = 'L2 - Desktop / Field Support'; L3 = 'L3 and above - SysAdmin / Engineer' }
foreach ($level in $all | Group-Object Level | Sort-Object Name) {
    [void]$md.AppendLine("`r`n## $($names[$level.Name]) ($($level.Count))")
    foreach ($cat in $level.Group | Group-Object Category) {
        [void]$md.AppendLine("`r`n### $($cat.Name)`r`n`r`n| Command | What it does | When and how to use it | Flags |`r`n| :--- | :--- | :--- | :--- |")
        foreach ($c in $cat.Group) {
            $flags = @(if ($c.RequiresAdmin) { 'admin' }; if ($c.IsChange) { 'changes' }; if ($c.IsDanger) { 'caution' }) -join ', '
            [void]$md.AppendLine("| **$(& $esc $c.Title)** | $(& $esc $c.Description) | $(& $esc $c.Usage) | $flags |")
        }
    }
}
[IO.File]::WriteAllText("$root\COMMANDS.md", $md.ToString(), (New-Object Text.UTF8Encoding $false))

# USB package
$pkg = Join-Path $root 'ZenCommand_USB_Package'
foreach ($d in 'scripts', 'config', 'logs', 'installers', 'docs\screenshots') { New-Item -ItemType Directory -Force (Join-Path $pkg $d) | Out-Null }
Copy-Item $exe, 'Run_As_Admin.bat', 'README.md', 'COMMANDS.md' $pkg -Force
Copy-Item 'scripts\*' "$pkg\scripts" -Force -Recurse
Copy-Item 'docs\screenshots\*' "$pkg\docs\screenshots" -Force
Copy-Item 'logs\README.txt' "$pkg\logs" -Force
Copy-Item 'installers\README.txt' "$pkg\installers" -Force
[IO.File]::WriteAllText("$pkg\config\custom_buttons.json", '[]')
[IO.File]::WriteAllText("$pkg\config\settings.json", '{"ThemeKey":"cyber_green"}')

New-Item -ItemType Directory -Force dist | Out-Null
$zip = "dist\ZenCommand_v${version}_Portable_USB.zip"
Compress-Archive "$pkg\*" $zip -Force
Write-Host "Built Zen Command v$version`n  $pkg`n  $root\$zip" -ForegroundColor Green
