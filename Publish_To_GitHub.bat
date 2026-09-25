@echo off
title Zen Command - GitHub Repository Publisher
color 0A
setlocal EnableDelayedExpansion

set "REPO_DIR=C:\Users\NewGen\.gemini\antigravity\scratch\zen-command"
set "GH_EXE=C:\Program Files\GitHub CLI\gh.exe"

cls
echo ======================================================================
echo           ZEN COMMAND v2.0 - GITHUB REPOSITORY PUBLISHER
echo ======================================================================
echo.
echo Local Project Directory: %REPO_DIR%
echo.

cd /d "%REPO_DIR%"

"%GH_EXE%" auth status >nul 2>&1
if %ERRORLEVEL% EQU 0 goto :AUTHENTICATED

:AUTH_MENU
echo [!] You are not yet authenticated with GitHub.
echo.
echo Please choose your preferred login method:
echo   [1] Web Browser Authorization (Opens browser with 1-click code)
echo   [2] Paste a Personal Access Token (Classic / Fine-Grained)
echo   [3] I already created an empty repo on GitHub (Enter URL manually)
echo.
set /p AUTH_CHOICE="Select option (1, 2, or 3): "

if "%AUTH_CHOICE%"=="1" goto :AUTH_WEB
if "%AUTH_CHOICE%"=="2" goto :AUTH_TOKEN
if "%AUTH_CHOICE%"=="3" goto :MANUAL_URL
echo Invalid choice. Try again.
echo.
goto :AUTH_MENU

:AUTH_WEB
echo.
echo Starting interactive web browser authorization...
"%GH_EXE%" auth login --web -p https -h github.com
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] Web authentication did not complete.
    echo Press any key to return to menu...
    pause >nul
    goto :AUTH_MENU
)
goto :AUTHENTICATED

:AUTH_TOKEN
echo.
echo Paste your GitHub Personal Access Token (with repo scope) below:
set /p GH_TOKEN_INPUT="Token: "
if "%GH_TOKEN_INPUT%"=="" (
    echo Token cannot be empty.
    goto :AUTH_MENU
)
echo %GH_TOKEN_INPUT% | "%GH_EXE%" auth login --with-token
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] Token authentication failed.
    pause
    goto :AUTH_MENU
)
goto :AUTHENTICATED

:AUTHENTICATED
echo.
echo ======================================================================
echo [*] GitHub Authentication Confirmed!
echo ======================================================================
echo.
set /p REPO_NAME="Enter repository name to create [default: zen-command]: "
if "%REPO_NAME%"=="" set "REPO_NAME=zen-command"

echo.
echo Creating and pushing public repository '%REPO_NAME%' to GitHub...
echo ----------------------------------------------------------------------
"%GH_EXE%" repo create %REPO_NAME% --public --source="%REPO_DIR%" --remote=origin --push

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ======================================================================
    echo [SUCCESS] Zen Command v2.0 successfully published to GitHub!
    echo ======================================================================
    echo.
    "%GH_EXE%" repo view --web
    goto :END
) else (
    echo.
    echo [!] Standard creation failed (possibly already created). Attempting git push...
    git push -u origin main
    goto :END
)

:MANUAL_URL
echo.
set /p REMOTE_URL="Paste your GitHub repository URL (e.g., https://github.com/user/zen-command.git): "
if "%REMOTE_URL%"=="" goto :AUTH_MENU
git remote remove origin 2>nul
git remote add origin %REMOTE_URL%
git branch -M main
git push -u origin main
if %ERRORLEVEL% EQU 0 (
    echo.
    echo [SUCCESS] Pushed successfully to %REMOTE_URL%!
)
goto :END

:END
echo.
echo ======================================================================
echo Done! Press any key to close this terminal.
echo ======================================================================
pause >nul
