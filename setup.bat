@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Tools\ProjectSetup\Setup-Project.ps1" %*
set "CODE=%ERRORLEVEL%"
echo.
pause
exit /b %CODE%
