@echo off
setlocal
cd /d "%~dp0_gui\LongTinh" || exit /b 1
set PYTHONUTF8=1
echo LONG TINH - LOCAL
echo 1. Ban thu di chuyen muot
echo 2. Ban Java goc
choice /c 12 /n /m "Chon 1 hoac 2: "
if errorlevel 2 (
 python play.py --original
) else (
 python play.py
)
if errorlevel 1 (
 echo Xem server.log va client.log trong _gui\LongTinh.
 pause
)
