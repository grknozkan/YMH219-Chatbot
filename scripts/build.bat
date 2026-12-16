@echo off
cd /d "%~dp0\.."
echo YMH219-Chatbot derleniyor...
dotnet build YMH219-Chatbot.sln -c Release
if %ERRORLEVEL% NEQ 0 (
    echo Derleme sirasinda hata olustu!
    pause
    exit /b %ERRORLEVEL%
)
echo Derleme basarili!
pause
