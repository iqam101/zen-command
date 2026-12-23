# Opens the real window off-screen with demo data and tests the FIND bar above the console.
param([string]$Exe = "$PSScriptRoot\..\bin\Release\ZenCommand.exe")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework
$work = Join-Path $env:TEMP "ZenCommandSearch_$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $work | Out-Null
Copy-Item $Exe "$work\ZenCommand.exe"
[void][Reflection.Assembly]::LoadFrom("$work\ZenCommand.exe")
$script:fail = 0
function Check($name, $got, $want) { if ("$got" -eq "$want") { Write-Host "ok   $name" } else { $script:fail++; Write-Host "FAIL $name`: got '$got', want '$want'" -ForegroundColor Red } }

[void](New-Object Windows.Application) # Not ZenCommand.App, which would open a second, normal window.
$w = New-Object ZenCommand.MainWindow
$w.WindowStartupLocation = 'Manual'; $w.Left = -5000; $w.ShowInTaskbar = $false; $w.ShowActivated = $false
$w.PrepareForScreenshot('')
$w.Show()
$box = $w.FindName('TxtConsoleOutput'); $find = $w.FindName('TxtFindOutput'); $count = $w.FindName('TxtFindCount'); $marks = $w.FindName('OutputHighlights')
$private = [Reflection.BindingFlags]'NonPublic,Instance'
function Settle { $w.Dispatcher.Invoke([Action] {}, [Windows.Threading.DispatcherPriority]::ApplicationIdle) }
function Click($name) { $w.FindName($name).RaiseEvent((New-Object Windows.RoutedEventArgs ([Windows.Controls.Primitives.ButtonBase]::ClickEvent))); Settle }
function Find($term) { $find.Text = $term; Settle }

$text = New-Object Text.StringBuilder
foreach ($i in 1..3000) { [void]$text.Append("line $i of the output" + $(if ($i % 500 -eq 0) { ' Error 0x80' } elseif ($i -eq 1234) { (' ' * 400) + 'FarRight' }) + "`r`n") }
$box.Text = $text.ToString(); Settle

Find 'error'
Check 'counts, any upper or lower case' $count.Text '1 OF 6'
Check 'current match is on screen and marked' $marks.HasCurrent $true
Click 'BtnFindNext'; Check 'next' $count.Text '2 OF 6'; Check 'next is on screen' $marks.HasCurrent $true
Click 'BtnFindPrevious'; Click 'BtnFindPrevious'
Check 'previous wraps round' $count.Text '6 OF 6'; Check 'last is on screen' $marks.HasCurrent $true
function Press($key) {
    $e = New-Object Windows.Input.KeyEventArgs ([Windows.Input.Keyboard]::PrimaryDevice, [Windows.PresentationSource]::FromVisual($w), 0, [Windows.Input.Key]$key)
    $e.RoutedEvent = [Windows.Input.Keyboard]::PreviewKeyDownEvent; $find.RaiseEvent($e); Settle
}
Find ''; Find 'error'; Press 'Enter'; Check 'Enter key' $count.Text '2 OF 6'
Press 'F3'; Check 'F3 key' $count.Text '3 OF 6'
$box.ScrollToHome(); Settle; Check 'marks follow the scrolling' $marks.MarkCount 0
Find 'farright'; Check 'scrolls sideways' $marks.HasCurrent $true; Check 'sideways offset' ($box.HorizontalOffset -gt 0) $true
Find 'line 1 '; Check 'scrolls back to the left' $box.HorizontalOffset 0
Find '0x80'; Click 'BtnFindNext'
$box.AppendText("new 0x80`r`n"); Settle; Check 'new output is counted, position kept' $count.Text '2 OF 7'
Find '.*['; Check 'special characters are plain text' $count.Text 'NO MATCH'; Check 'no marks left' $marks.MarkCount 0

$header = '[12:00:00] > Second command'
$w.GetType().GetField('_lastRunHeader', $private).SetValue($w, $header)
$box.AppendText("$header`r`nresult: error`r`n"); Settle
Find 'error'; Check 'starts at the latest command' $count.Text '7 OF 7'
Find 'line 5 '; Check 'falls back to older output' $count.Text '1 OF 1'

Find 'e'; Check 'many matches' ([int]($count.Text -split ' ')[2] -gt 6000) $true
Click 'BtnClearTerminal'; Check 'clearing the console' $count.Text 'NO MATCH'
Click 'BtnFindClear'; Check 'clearing the search' "$($find.Text)$($count.Text)" ''

$box.Text = $text.ToString() * 9; Settle
$t = [Diagnostics.Stopwatch]::StartNew(); Find 'error'; Click 'BtnFindPrevious'; $ms = $t.ElapsedMilliseconds
Check "fast on $([int]($box.Text.Length / 1000))k characters ($ms ms)" ($ms -lt 3000) $true

$w.Close()
if ($script:fail) { Write-Host "$($script:fail) search test(s) failed." -ForegroundColor Red; exit 1 }
Write-Host 'All search tests passed.' -ForegroundColor Green
