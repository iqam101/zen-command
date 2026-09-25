Write-Host "=== ZEN COMMAND: RESTART PRINT SPOOLER & PURGE QUEUE ===" -ForegroundColor Cyan
Write-Host "1. Stopping Print Spooler service..." -ForegroundColor Yellow
Stop-Service -Name Spooler -Force

$spoolDir = "$env:SystemRoot\System32\spool\PRINTERS"
if (Test-Path $spoolDir) {
    $stuckJobs = Get-ChildItem -Path "$spoolDir\*" -Force
    if ($stuckJobs) {
        Write-Host "2. Deleting $($stuckJobs.Count) stuck spool file(s)..." -ForegroundColor Yellow
        Remove-Item "$spoolDir\*" -Force -Recurse -ErrorAction SilentlyContinue
    } else {
        Write-Host "2. No stuck print jobs found in queue folder." -ForegroundColor Yellow
    }
}

Write-Host "3. Starting Print Spooler service..." -ForegroundColor Yellow
Start-Service -Name Spooler

Write-Host "Print Spooler is now running fresh!" -ForegroundColor Green
Get-Service -Name Spooler | Select-Object Status, Name, DisplayName | Format-Table
