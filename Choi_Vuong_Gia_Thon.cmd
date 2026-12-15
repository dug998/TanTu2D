@echo off
setlocal
cd /d "%~dp0"
set "GAME=%CD%\_gui\VuongGiaThon\TanTu.exe"
if not exist "%GAME%" (
  echo Chua co ban Windows thu nghiem. Xem docs\TIEN_DO.md.
  pause
  exit /b 1
)
powershell.exe -NoProfile -Command "if (Get-NetTCPConnection -LocalPort 7777 -State Listen -ErrorAction SilentlyContinue) { exit 0 } else { exit 1 }"
if errorlevel 1 (
  start "Tan Tu - Server" "%ComSpec%" /c call "server\chay_server.cmd"
  powershell.exe -NoProfile -Command "for ($i=0;$i -lt 60;$i++) { if (Get-NetTCPConnection -LocalPort 7777 -State Listen -ErrorAction SilentlyContinue) { exit 0 }; Start-Sleep -Seconds 1 }; exit 1"
  if errorlevel 1 (
    echo Server chua san sang. Kiem tra cua so Tan Tu - Server.
    pause
    exit /b 1
  )
)
start "" "%GAME%" -screen-fullscreen 0 -screen-width 1280 -screen-height 720
