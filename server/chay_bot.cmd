@echo off
rem 2 bot di lai o Vuong Gia Thon de thu (server phai dang chay). Them --kiem-loi de chay test giao thuc.
set DOTNET=D:\dotnet8\dotnet.exe
set DOTNET_ROOT=D:\dotnet8
cd /d "%~dp0"
"%DOTNET%" build Game.Bot -nologo -v q
start "Bot1" "%DOTNET%" Game.Bot\bin\Debug\net8.0\Game.Bot.dll bot1 Bot1 120
start "Bot2" "%DOTNET%" Game.Bot\bin\Debug\net8.0\Game.Bot.dll bot2 Bot2 120
