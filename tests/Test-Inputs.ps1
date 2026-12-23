# Reads every drop-down list on this PC, and tests the input window off-screen with demo data. Changes nothing.
param([string]$Exe = "$PSScriptRoot\..\bin\Release\ZenCommand.exe")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework
$work = Join-Path $env:TEMP "ZenCommandInputs_$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $work | Out-Null
Copy-Item $Exe "$work\ZenCommand.exe"
[void][Reflection.Assembly]::LoadFrom("$work\ZenCommand.exe")
$script:fail = 0
function Check($name, $got, $want) { if ("$got" -eq "$want") { Write-Host "ok   $name" } else { $script:fail++; Write-Host "FAIL $name`: got '$got', want '$want'" -ForegroundColor Red } }

$lists = @{}
foreach ($n in [ZenCommand.Services.PickLists]::Names) {
    try { $lists[$n] = [ZenCommand.Services.PickLists]::Get($n); Write-Host "ok   list $n ($($lists[$n].Count))" } catch { Check "list $n" $_.Exception.InnerException.Message '' }
}
function Same($n, $want) { Check "$n match Windows" (($lists[$n].Value | Sort-Object) -join '|') (($want | Sort-Object -Unique) -join '|') }
Same 'printers' (Get-Printer).Name
Same 'printerdrivers' (Get-PrinterDriver).Name
Same 'localusers' (Get-LocalUser).Name
Check 'default printer is marked' ($lists.printers | Where-Object IsCurrent).Value (Get-CimInstance Win32_Printer -Filter 'Default=TRUE').Name
Check 'service list has the spooler' @($lists.services | Where-Object Value -eq 'Spooler').Count 1
Check 'drive list has the system drive' @($lists.drives | Where-Object Value -eq $env:SystemDrive[0]).Count 1

[void](New-Object Windows.Application) # Not ZenCommand.App, which would open a second, normal window.
$w = New-Object ZenCommand.MainWindow
$w.WindowStartupLocation = 'Manual'; $w.Left = -5000; $w.ShowInTaskbar = $false; $w.ShowActivated = $false
$w.PrepareForScreenshot('')
$w.Show()
$fields = $w.FindName('PreRunFields'); $err = $w.FindName('TxtPreRunError')
$read = $w.GetType().GetMethod('ReadInputs', [Reflection.BindingFlags]'NonPublic,Instance')
function Open($id) {
    $w.ShowDialogForScreenshot('prerun', $id)
    $w.Dispatcher.Invoke([Action] {}, [Windows.Threading.DispatcherPriority]::ApplicationIdle)
    $script:combo = $fields.Children | Where-Object { $_ -is [Windows.Controls.ComboBox] } | Select-Object -First 1
    $script:text = $fields.Children | Where-Object { $_ -is [Windows.Controls.TextBox] } | Select-Object -First 1
}
function Value($name) { $v = $read.Invoke($w, @()); if ($null -eq $v) { 'missing' } else { $v[$name] } }

Open 'l1_set_default_printer'
Check 'shows the list, not the text box' "$($combo.Visibility)/$($text.Visibility)" 'Visible/Collapsed'
Check 'nothing is chosen for the user' (Value 'PrinterName') 'missing'
Check 'asks to choose' $err.Text 'Please choose: Printer'
$combo.SelectedIndex = 2
Check 'chosen printer' (Value 'PrinterName') 'Canon Color 2nd Floor'
Check 'message is cleared' $err.Text ''
$combo.SelectedIndex = $combo.Items.Count - 1
Check 'switches to typing' "$($combo.Visibility)/$($text.Visibility)" 'Collapsed/Visible'
$text.Text = '\\srv\Other printer'
Check 'typed printer' (Value 'PrinterName') '\\srv\Other printer'
Open 'l1_test_page'; Check 'test page starts with the default printer' (Value 'PrinterName') 'HP LaserJet Front Desk'
Open 'l2_remove_printer'; Check 'removing never preselects a printer' (Value 'PrinterName') 'missing'
Open 'l1_ping_host'; Check 'plain text fields still work' (Value 'Target') '8.8.8.8'
$w.Close()
if ($script:fail) { Write-Host "$($script:fail) input test(s) failed." -ForegroundColor Red; exit 1 }
Write-Host 'All input tests passed.' -ForegroundColor Green
