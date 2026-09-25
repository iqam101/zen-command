Write-Host "=== ZEN COMMAND: LAST REBOOT & UPTIME AUDIT ===" -ForegroundColor Cyan
$os = Get-CimInstance Win32_OperatingSystem
$uptime = (Get-Date) - $os.LastBootUpTime

[PSCustomObject]@{
    "Computer Name" = $env:COMPUTERNAME
    "Current User"  = "$env:USERDOMAIN\$env:USERNAME"
    "Last Boot Time"= $os.LastBootUpTime
    "Uptime"        = "$($uptime.Days) days, $($uptime.Hours) hours, $($uptime.Minutes) minutes"
    "OS Version"    = $os.Caption
} | Format-List

Write-Host "Recent Shutdown/Reboot Events in System Log:" -ForegroundColor Yellow
Get-WinEvent -FilterHashtable @{LogName='System'; Id=1074, 6005, 6006, 6008} -MaxEvents 5 -ErrorAction SilentlyContinue |
    Select-Object TimeCreated, Id, Message | Format-Table -Wrap
