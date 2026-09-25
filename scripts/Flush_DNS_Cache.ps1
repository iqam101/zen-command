Write-Host "=== ZEN COMMAND: FLUSH & REGISTER DNS ===" -ForegroundColor Cyan
Write-Host "Flushing local DNS resolver cache..." -ForegroundColor Yellow
ipconfig /flushdns

Write-Host "Initiating dynamic DNS registration..." -ForegroundColor Yellow
ipconfig /registerdns

Write-Host "DNS cache cleared and re-registration initiated successfully." -ForegroundColor Green
