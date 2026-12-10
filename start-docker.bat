@echo off
echo =========================================
echo Starting Task Management System (Docker)
echo =========================================

echo [1/3] Starting Docker containers...
docker compose up -d --build

echo [2/3] Waiting for API to start...
timeout /t 10 /nobreak >nul

echo [3/3] Starting WPF Client...
start "WPF Client" cmd /k "dotnet run --project src/TaskManagement.WpfClient"

echo =========================================
echo DONE! Application is running.
echo API: http://localhost:5191
echo =========================================