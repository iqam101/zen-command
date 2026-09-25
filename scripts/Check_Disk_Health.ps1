Write-Host "==========================================================================" -ForegroundColor Cyan
Write-Host "                ZEN COMMAND: DRIVE HEALTH & PARTITION AUDIT               " -ForegroundColor Cyan
Write-Host "==========================================================================" -ForegroundColor Cyan

Write-Host "`n1. Physical Disk Health & SMART Status:" -ForegroundColor Yellow
try {
    Get-PhysicalDisk | Select-Object DeviceId, FriendlyName, MediaType, BusType, OperationalStatus, HealthStatus | Format-Table -AutoSize
} catch {
    Write-Warning "Physical disk query requires administrator privileges."
}

Write-Host "`n2. Logical Volumes & Free Space:" -ForegroundColor Yellow
Get-Volume | Select-Object DriveLetter, FileSystemLabel, FileSystem, DriveType, 
    @{N='Size (GB)';E={[math]::Round($_.Size / 1GB, 2)}}, 
    @{N='Free (GB)';E={[math]::Round($_.SizeRemaining / 1GB, 2)}}, 
    @{N='% Free';E={if ($_.Size -gt 0) { [math]::Round(($_.SizeRemaining / $_.Size) * 100) } else { 0 }}},
    HealthStatus | Format-Table -AutoSize
