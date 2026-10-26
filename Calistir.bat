@echo off
chcp 65001 >nul
title SinemaBilet
cd /d "%~dp0SinemaBilet"

set "DOTNET=%USERPROFILE%\.dotnet\dotnet.exe"
if exist "%DOTNET%" goto calistir

where dotnet >nul 2>nul
if %errorlevel%==0 (
    set "DOTNET=dotnet"
    goto calistir
)

echo.
echo  [HATA] .NET 8 SDK bulunamadi.
echo  https://dotnet.microsoft.com/download/dotnet/8.0 adresinden kurabilirsiniz.
echo.
pause
exit /b 1

:calistir
set DOTNET_CLI_TELEMETRY_OPTOUT=1
set DOTNET_NOLOGO=1
echo.
echo  ==============================================
echo    SinemaBilet baslatiliyor...
echo    Adres : http://localhost:5080
echo    Tarayici birazdan otomatik acilacak.
echo    Kapatmak icin bu pencerede Ctrl+C basin.
echo  ==============================================
echo.
"%DOTNET%" run --launch-profile http
echo.
pause
