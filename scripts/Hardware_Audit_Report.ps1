Write-Host "==========================================================================" -ForegroundColor Cyan
Write-Host "                ZEN COMMAND: FULL HARDWARE & SYSTEM AUDIT                " -ForegroundColor Cyan
Write-Host "==========================================================================" -ForegroundColor Cyan

$cs = Get-CimInstance Win32_ComputerSystem
$os = Get-CimInstance Win32_OperatingSystem
$bios = Get-CimInstance Win32_BIOS
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1
$disks = Get-PhysicalDisk -ErrorAction SilentlyContinue

Write-Host "`n[COMPUTER & MOTHERBOARD]" -ForegroundColor Yellow
[PSCustomObject]@{
    "Machine Name"     = $cs.Name
    "Manufacturer"     = $cs.Manufacturer
    "Model"            = $cs.Model
    "System Type"      = $cs.SystemType
    "BIOS Version"     = $bios.SMBIOSBIOSVersion
    "BIOS Release"     = $bios.ReleaseDate
} | Format-List

Write-Host "[OPERATING SYSTEM]" -ForegroundColor Yellow
[PSCustomObject]@{
    "OS Name"          = $os.Caption
    "OS Version"       = $os.Version
    "Build Number"     = $os.BuildNumber
    "Architecture"     = $os.OSArchitecture
    "Install Date"     = $os.InstallDate
    "Last Boot Time"   = $os.LastBootUpTime
} | Format-List

Write-Host "[PROCESSOR & MEMORY]" -ForegroundColor Yellow
[PSCustomObject]@{
    "Processor"        = $cpu.Name
    "Cores / Threads"  = "$($cpu.NumberOfCores) Cores / $($cpu.NumberOfLogicalProcessors) Threads"
    "Total RAM (GB)"   = [math]::Round($cs.TotalPhysicalMemory / 1GB, 2)
    "Free RAM (GB)"    = [math]::Round($os.FreePhysicalMemory / 1MB, 2)
} | Format-List

if ($disks) {
    Write-Host "[PHYSICAL STORAGE DRIVES]" -ForegroundColor Yellow
    $disks | Select-Object DeviceId, FriendlyName, MediaType, BusType, HealthStatus, @{N='Size (GB)';E={[math]::Round($_.Size / 1GB, 1)}} | Format-Table -AutoSize
}
