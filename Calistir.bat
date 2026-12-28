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
set "SINEMA_PG=%LOCALAPPDATA%\SinemaBilet\PostgreSQL17"
if not exist "%SINEMA_PG%\data\PG_VERSION" goto web
"%SINEMA_PG%\pgsql\bin\pg_ctl.exe" -D "%SINEMA_PG%\data" status >nul 2>nul
if not errorlevel 1 goto web
"%SINEMA_PG%\pgsql\bin\pg_ctl.exe" -D "%SINEMA_PG%\data" -l "%SINEMA_PG%\postgres.log" -w start
if errorlevel 1 (
    echo [HATA] Yerel PostgreSQL baslatilamadi.
    pause
    exit /b 1
)

:web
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
