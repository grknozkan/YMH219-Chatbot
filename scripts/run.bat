@echo off
cd /d "%~dp0\.."
echo YMH219-Chatbot baslatiliyor...
dotnet run --project src\ChatbotApp\ChatbotApp.csproj
