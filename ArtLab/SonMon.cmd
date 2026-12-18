@echo off
setlocal
set "player=%~dp0SonMon\Play\TanTu.exe"
if not exist "%player%" goto missing
for %%I in ("%player%") do if %%~zI LSS 1024 goto missing
if not exist "%~dp0tmp\" mkdir "%~dp0tmp" || exit /b 1
start "" /D "%~dp0SonMon\Play" "%player%" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "%~dp0tmp\sonmon-play.txt"
exit /b %errorlevel%
:missing
echo Run git lfs pull in the TanTu2D checkout, then try again.
pause
exit /b 1
