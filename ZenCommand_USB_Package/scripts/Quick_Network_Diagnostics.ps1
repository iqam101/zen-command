Write-Host "=== ZEN COMMAND: NETWORK DIAGNOSTICS SUITE ===" -ForegroundColor Cyan

$gw = (Get-NetRoute -DestinationPrefix '0.0.0.0/0' -ErrorAction SilentlyContinue).NextHop | Select-Object -First 1
if ($gw) {
    Write-Host "`n1. Testing Default Gateway ($gw)..." -ForegroundColor Yellow
    Test-Connection -ComputerName $gw -Count 2 | Select-Object Address, ResponseTime, StatusCode | Format-Table
}

Write-Host "`n2. Testing Internet DNS (8.8.8.8)..." -ForegroundColor Yellow
Test-Connection -ComputerName 8.8.8.8 -Count 2 | Select-Object Address, ResponseTime, StatusCode | Format-Table

Write-Host "`n3. Testing DNS Hostname Resolution (microsoft.com)..." -ForegroundColor Yellow
try {
    Resolve-DnsName -Name "microsoft.com" -ErrorAction Stop | Select-Object -First 2 Name, IP4Address | Format-Table
    Write-Host "DNS Resolution: SUCCESS" -ForegroundColor Green
} catch {
    Write-Host "DNS Resolution: FAILED ($($_))" -ForegroundColor Red
}

Write-Host "`n4. Active IP Configuration:" -ForegroundColor Yellow
ipconfig | Select-String "IPv4|Default Gateway|Subnet"
