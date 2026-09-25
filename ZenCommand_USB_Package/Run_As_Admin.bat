@echo off
:: ============================================================================
:: ZEN COMMAND - Admin Elevation Launcher for USB
:: ============================================================================
net session >nul 2>&1
if %errorLevel% == 0 (
    start "" "%~dp0ZenCommand.exe"
) else (
    powershell -Command "Start-Process '%~dp0ZenCommand.exe' -Verb RunAs"
)
exit /b
