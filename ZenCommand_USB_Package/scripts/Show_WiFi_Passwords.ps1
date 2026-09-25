Write-Host "=== ZEN COMMAND: REVEAL SAVED WI-FI KEYS ===" -ForegroundColor Cyan
$profiles = (netsh wlan show profiles) | Select-String "\:(.+)$" | ForEach-Object { $_.Matches.Groups[1].Value.Trim() }

if (-not $profiles) {
    Write-Host "No saved Wi-Fi profiles found on this machine." -ForegroundColor Yellow
    exit
}

$results = @()
foreach ($name in $profiles) {
    $detail = (netsh wlan show profile name="$name" key=clear)
    $keyMatch = ($detail | Select-String "Key Content\W+\:(.+)$").Matches.Groups[1].Value.Trim()
    $authMatch = ($detail | Select-String "Authentication\W+\:(.+)$").Matches.Groups[1].Value.Trim()
    $results += [PSCustomObject]@{
        "SSID Network"   = $name
        "Authentication" = if ($authMatch) { $authMatch } else { "Unknown" }
        "Wi-Fi Password" = if ($keyMatch) { $keyMatch } else { "<Open/None>" }
    }
}

$results | Format-Table -AutoSize
