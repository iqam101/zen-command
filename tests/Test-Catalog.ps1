# Checks every built-in command without running it, plus the quoting, parameter and update logic.
# Run build.ps1 first, then: powershell -ExecutionPolicy Bypass -File tests\Test-Catalog.ps1
param([string]$Exe = "$PSScriptRoot\..\bin\Release\ZenCommand.exe")

$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path $Exe)))
function T($name) { $asm.GetType("ZenCommand.$name") }
$ErrorActionPreference = 'Stop'
$repo = T 'Services.CommandRepository'; $exec = T 'Services.ScriptExecutionService'; $update = T 'Services.UpdateService'
$script:fail = 0
function Check($ok, $what) { if (-not $ok) { $script:fail++; Write-Host "FAIL: $what" -ForegroundColor Red } }

$all = $repo::GetPredefinedCommands()
Check ($all.Count -gt 200) "only $($all.Count) commands"
$all | Group-Object Id | Where-Object Count -gt 1 | ForEach-Object { Check $false "duplicate id $($_.Name)" }
$all | Group-Object Title | Where-Object Count -gt 1 | ForEach-Object { Check $false "duplicate title $($_.Name)" }

$order = (T 'Services.CommandRepository').GetField('CategoryOrder', 'NonPublic,Static').GetValue($null)
foreach ($c in $all) {
    Check ($c.Category -in $order) "$($c.Id): unknown category '$($c.Category)'"
    foreach ($f in 'Title', 'Category', 'Description', 'Usage', 'Script', 'Icon', 'Tags') { Check $c.$f "$($c.Id): $f is empty" }
    Check ($c.Level -in 'L1', 'L2', 'L3') "$($c.Id): level '$($c.Level)'"
    Check ($c.Risk -in 'safe', 'change', 'danger') "$($c.Id): risk '$($c.Risk)'"
    $tokens = $null; $errors = $null
    $ast = [Management.Automation.Language.Parser]::ParseInput($c.Script, [ref]$tokens, [ref]$errors)
    Check (-not $errors) "$($c.Id): $($errors | Select-Object -First 1)"
    $used = $ast.FindAll({ $args[0] -is [Management.Automation.Language.VariableExpressionAst] }, $true).VariablePath.UserPath
    foreach ($p in $c.Parameters) { Check ($used -contains $p.Name) "$($c.Id): parameter $($p.Name) is not used" }
    foreach ($p in $c.Parameters | Where-Object List) { Check ((T 'Services.PickLists')::Names -contains $p.List) "$($c.Id): unknown list $($p.List)" }
    Check ($c.Script -notmatch 'Read-Host|Get-Credential' -or $c.Interactive) "$($c.Id): asks for input but is not 'mode: terminal'"
    $a = $exec::BuildEmbeddedArguments($c, $null)
    Check ($a.Length -lt 32000) "$($c.Id): command line too long"
}

# Hostile parameter text must come back unchanged, and must not run as code.
$cmd = [Activator]::CreateInstance((T 'Models.CommandItem'))
$prm = [Activator]::CreateInstance((T 'Models.CommandParameter')); $prm.Name = 'Value'; $prm.Label = 'Value'
$cmd.Parameters.Add($prm)
$cmd.Script = 'Write-Host "[$Value]"; Write-Host "C:\dir\"'
$dict = New-Object 'System.Collections.Generic.Dictionary[string,string]'
$evil = "a'; Write-Host HACKED; '" + [char]0x2019 + '; Write-Host HACKED; "$(1+1)" \" C:\x\'
$dict['Value'] = $evil
$psi = New-Object Diagnostics.ProcessStartInfo 'powershell.exe', ($exec::BuildEmbeddedArguments($cmd, $dict))
$psi.UseShellExecute = $false; $psi.RedirectStandardOutput = $true; $psi.CreateNoWindow = $true; $psi.StandardOutputEncoding = [Text.Encoding]::UTF8
$p = [Diagnostics.Process]::Start($psi); $out = $p.StandardOutput.ReadToEnd().Trim([char]0xFEFF).Trim() -split "`r?`n"; $p.WaitForExit()
Check ($out[0] -ceq "[$evil]" -and $out[1] -ceq 'C:\dir\' -and $out.Count -eq 2) "quoting: got $($out -join ' / ')"

# Update logic
$json = '{"tag_name":"v2.2.0","body":"n","assets":[{"name":"ZenCommand_v2.2.0_Portable_USB.zip","size":5,"digest":"sha256:ab","browser_download_url":"https://github.com/x"}]}'
$r = $update::ParseRelease($json)
Check ($r.Version -eq [version]'2.2.0' -and $r.Sha256 -eq 'ab') 'release parsing'
Check $update::IsNewer('2.10.0', '2.9.0.0') '2.10 should be newer than 2.9'
Check (-not $update::IsNewer('2.1.0', '2.1.0.0')) '2.1.0 should equal 2.1.0.0'

$all | Group-Object Level | Sort-Object Name | ForEach-Object { Write-Host "$($_.Name): $($_.Count) commands" }
if ($script:fail) { Write-Host "$($script:fail) check(s) failed." -ForegroundColor Red; exit 1 }
Write-Host "All checks passed for $($all.Count) commands." -ForegroundColor Green
