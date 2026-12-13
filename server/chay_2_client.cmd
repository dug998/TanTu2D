@echo off
rem Mo 2 client Windows (cua so 1280x720) de thu nhieu nguoi tren mot may.
rem Ban build mac dinh o D:\_build\TanTu_win (build tu Unity: File > Build Profiles > Windows).
set EXE=D:\_build\TanTu_win\TanTu.exe
if not "%~1"=="" set EXE=%~1
if not exist "%EXE%" (
  echo Khong thay %EXE%. Build Windows truoc, hoac truyen duong dan exe lam tham so.
  pause
  exit /b 1
)
start "" "%EXE%" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "%~dp0logs\client1.log"
start "" "%EXE%" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "%~dp0logs\client2.log"
