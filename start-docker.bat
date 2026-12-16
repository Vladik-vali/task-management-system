@echo off
echo =========================================
echo Starting Task Management System (Docker)
echo =========================================

echo [1/3] Starting Docker containers...
docker compose up -d --build

echo [2/3] Waiting for API to be ready...
set /a attempts=0
:waitloop
set /a attempts+=1
curl -s -o nul -w "%%{http_code}" http://localhost:5191/api/projects > temp.txt
set /p code=<temp.txt
del temp.txt
if "%code%"=="401" goto ready
if "%code%"=="200" goto ready
if %attempts% GEQ 30 (
    echo API did not start in time. Check logs: docker compose logs api
    pause
    exit /b 1
)
timeout /t 2 /nobreak >nul
goto waitloop

:ready
echo API is ready!
echo [3/3] Starting WPF Client...
start "WPF Client" cmd /k "dotnet run --project src/TaskManagement.WpfClient"

echo =========================================
echo DONE! Application is running.
echo API: http://localhost:5191
echo =========================================