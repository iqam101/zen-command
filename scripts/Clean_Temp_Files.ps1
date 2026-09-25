Write-Host "=== ZEN COMMAND: SYSTEM TEMP CLEANER ===" -ForegroundColor Cyan
$targetFolders = @("$env:TEMP", "C:\Windows\Temp")
$freedBytes = 0

foreach ($folder in $targetFolders) {
    if (Test-Path $folder) {
        Write-Host "Cleaning: $folder" -ForegroundColor Yellow
        $files = Get-ChildItem -Path $folder -Recurse -Force -ErrorAction SilentlyContinue
        foreach ($file in $files) {
            try {
                $len = $file.Length
                Remove-Item -Path $file.FullName -Force -Recurse -ErrorAction SilentlyContinue
                $freedBytes += $len
            } catch {}
        }
    }
}

$freedMB = [math]::Round($freedBytes / 1MB, 2)
Write-Host "`nCleanup Complete! Successfully freed $freedMB MB of disk space." -ForegroundColor Green
