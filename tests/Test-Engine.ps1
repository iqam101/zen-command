# Runs harmless commands through the real engine, and tests the updater in a temporary folder.
param([string]$Exe = "$PSScriptRoot\..\bin\Release\ZenCommand.exe")
$ErrorActionPreference = 'Stop'
$Exe = (Resolve-Path $Exe).Path
$work = Join-Path $env:TEMP "ZenCommandTest_$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $work, "$work\app\scripts", "$work\app\config", "$work\pkg\scripts", "$work\pkg\config", "$work\pkg\docs" | Out-Null
$lib = "$work\ZenCommand.dll"; Copy-Item $Exe $lib

Add-Type -ReferencedAssemblies $lib, 'System.Core', 'WindowsBase', 'System.Web.Extensions' -OutputAssembly "$work\Engine.dll" -TypeDefinition @'
using System; using System.Collections.Generic; using System.Threading; using System.Threading.Tasks;
using ZenCommand.Models; using ZenCommand.Services;
public static class Engine {
    public static string Run(string script, string interpreter, int stopAfterMs) {
        var log = new List<string>(); string end = "";
        var s = new ScriptExecutionService();
        s.OutputReceived += (o, e) => { lock (log) log.Add((e.IsError ? "E:" : "") + e.Text); };
        s.ExecutionCompleted += (o, e) => end = e.WasCancelled ? "stopped" : "exit" + e.ExitCode + (e.HadErrors ? "+errors" : "");
        var t = s.ExecuteCommandAsync(new CommandItem { Title = "test", Script = script, Interpreter = interpreter }, null);
        if (stopAfterMs > 0) { Thread.Sleep(stopAfterMs); s.CancelCurrent(); }
        if (!t.Wait(30000)) return "hang";
        lock (log) return end + "|" + string.Join("/", log.ToArray());
    }
}
'@
[void][Reflection.Assembly]::LoadFrom($lib)
[void][Reflection.Assembly]::LoadFrom("$work\Engine.dll")
$script:fail = 0
function Check($name, $got, $want) { if ($got -like $want) { Write-Host "ok   $name" } else { $script:fail++; Write-Host "FAIL $name`: $got" -ForegroundColor Red } }
function Fails($name, $want, $block) { try { & $block; Check $name 'no error' $want } catch { Check $name $_.Exception.InnerException.Message $want } }

try {
    Check 'quotes and variables' ([Engine]::Run('$n = 2; Write-Host "Found $($n + 1) item(s)"', 'PowerShell', 0)) 'exit0|Found 3 item(s)'
    Check 'exit code' ([Engine]::Run('cmd /c exit 7', 'PowerShell', 0)) 'exit7|*'
    Check 'errors are reported' ([Engine]::Run('Get-Item C:\no-such-file-zc', 'PowerShell', 0)) 'exit0+errors|*'
    Check 'Unicode output' ([Engine]::Run('Write-Host ([char]0xE9 + [char]0x4E2D)', 'PowerShell', 0)) ('exit0|' + [char]0xE9 + [char]0x4E2D)
    Check 'batch with several lines' ([Engine]::Run("@echo off`nset /a X=1+1 >nul`necho sum %X%", 'Batch', 0)) 'exit0|sum 2'
    Check 'stop button' ([Engine]::Run('Start-Sleep 25', 'PowerShell', 2500)) 'stopped|*'

    # A program folder in use, with personal files that an update must keep.
    $app = "$work\app"
    Set-Content "$app\ZenCommand.exe" 'old program'
    Set-Content "$app\config\settings.json" 'my settings'
    Set-Content "$app\scripts\Mine.ps1" 'my script'
    Set-Content "$app\scripts\Bundled.ps1" 'edited by me'
    Copy-Item $Exe "$work\pkg\ZenCommand.exe"; Set-Content "$work\pkg\scripts\Bundled.ps1" 'new version'
    Set-Content "$work\pkg\config\settings.json" 'defaults'; Set-Content "$work\pkg\docs\a.txt" 'new docs'
    Compress-Archive "$work\pkg\*" "$work\u.zip"
    $svc = New-Object ZenCommand.Services.UpdateService "$app\ZenCommand.exe"
    $rel = New-Object ZenCommand.Services.ReleaseInfo
    $rel.Version = [Reflection.AssemblyName]::GetAssemblyName($Exe).Version

    $rel.Sha256 = '00'
    Fails 'wrong checksum is refused' '*checksum mismatch*' { $svc.Install("$work\u.zip", $rel, "$work\x1") }
    $rel.Sha256 = (Get-FileHash "$work\u.zip").Hash
    $good = $rel.Version; $rel.Version = '99.0.0'
    Fails 'wrong version is refused' '*different version*' { $svc.Install("$work\u.zip", $rel, "$work\x2") }
    Check 'program untouched after refusals' (Get-Content "$app\ZenCommand.exe") 'old program'

    $rel.Version = $good
    Copy-Item "$env:windir\System32\PING.EXE" "$app\ZenCommand.previous.exe" # Stands in for an older copy that is still open.
    $open = Start-Process "$app\ZenCommand.previous.exe" '-n 60 127.0.0.1' -WindowStyle Hidden -PassThru
    try { $svc.Install("$work\u.zip", $rel, "$work\x3") } finally { $open.Kill(); $open.WaitForExit() }
    Check 'older copy that is still open is renamed' @(Get-ChildItem "$app\ZenCommand.older_*.exe").Count 1
    Check 'program replaced' (Get-FileHash "$app\ZenCommand.exe").Hash (Get-FileHash $Exe).Hash
    Check 'old program kept' (Get-Content "$app\ZenCommand.previous.exe") 'old program'
    Check 'settings kept' (Get-Content "$app\config\settings.json") 'my settings'
    Check 'documents updated' (Get-Content "$app\docs\a.txt") 'new docs'
    Check 'own script kept' (Get-Content "$app\scripts\Mine.ps1") 'my script'
    Check 'bundled script updated' (Get-Content "$app\scripts\Bundled.ps1") 'new version'
    Check 'edited script backed up' (Get-Content "$app\scripts\backup\*Bundled.ps1") 'edited by me'
}
finally {
    # The loaded libraries stay locked until PowerShell exits, so they are left for the system cleanup.
    Get-ChildItem $work -Exclude *.dll | Remove-Item -Recurse -Force
}
if ($script:fail) { Write-Host "$($script:fail) test(s) failed." -ForegroundColor Red; exit 1 }
Write-Host 'All engine and update tests passed.' -ForegroundColor Green
