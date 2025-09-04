@echo off
REM Mini-Microservice - Quick Start Script

echo.
echo 🚀 Mini-Microservice - Quick Start
echo ===============================
echo.

echo Checking migration status...
call check-migrations.bat

echo.
echo Starting Docker containers...
docker compose up --build

pause
