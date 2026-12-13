@echo off
rem Chay server Tan Tu tren may nay. Duong dan cai dat (o C day nen cai o D) - doi neu may khac.
set MYSQL_DIR=D:\mysql8
set DOTNET=D:\dotnet8\dotnet.exe
set DOTNET_ROOT=D:\dotnet8
set DOTNET_CLI_TELEMETRY_OPTOUT=1
set NUGET_PACKAGES=D:\nuget\packages
set NUGET_HTTP_CACHE_PATH=D:\nuget\http-cache
cd /d "%~dp0"

"%MYSQL_DIR%\bin\mysqladmin.exe" -uroot --connect-timeout=2 ping >nul 2>&1
if errorlevel 1 (
  echo Bat MySQL...
  start "MySQL" /min "%MYSQL_DIR%\bin\mysqld.exe" --defaults-file="%MYSQL_DIR%\my.ini" --console
  timeout /t 5 /nobreak >nul
)

"%DOTNET%" run --project Game.Server -c Release
pause
