@echo off
echo Starting Database...
net start postgresql-x64-17 >nul 2>&1

echo Starting API Server...
start "API Server" cmd /k "dotnet run --project src/TaskManagement.Api"

timeout /t 5 /nobreak >nul

echo Starting WPF Client...
start "WPF Client" cmd /k "dotnet run --project src/TaskManagement.WpfClient"

exit