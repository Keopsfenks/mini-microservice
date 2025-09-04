@echo off
setlocal enabledelayedexpansion
REM Mini-Microservice - Database Migration Setup Script (Batch)
REM Bu script tüm servislerin migration dosyalarını oluşturur

echo.
echo Mini-Microservice - Database Migration Setup
echo ==========================================
echo.

REM Check if .NET CLI is available
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo .NET CLI not found. Please install .NET 9.0 SDK.
    pause
    exit /b 1
)

for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VERSION=%%i
echo .NET CLI found (Version: %DOTNET_VERSION%)

REM Base directory
set BASE_DIR=src\backend\Services

echo Creating database migrations for all services...

REM Process Auth Service
echo.
echo Processing Auth Service...
set API_PROJECT=%BASE_DIR%\Auth\Auth.Api
set INFRASTRUCTURE_PROJECT=%BASE_DIR%\Auth\Auth.Infrastructure

if not exist "!API_PROJECT!" (
    echo API project not found: !API_PROJECT!
    goto :process_catalog
)

if not exist "!INFRASTRUCTURE_PROJECT!" (
    echo Infrastructure project not found: !INFRASTRUCTURE_PROJECT!
    goto :process_catalog
)

REM Check if migrations folder exists and has files
set MIGRATIONS_DIR=!INFRASTRUCTURE_PROJECT!\Migrations

if exist "!MIGRATIONS_DIR!" (
    dir /b "!MIGRATIONS_DIR!\*.cs" 2>nul | findstr /v "ContextModelSnapshot.cs" >nul
    if not errorlevel 1 (
        echo Migrations already exist for Auth service. Skipping...
        goto :process_catalog
    )
)

echo Creating initial migration for Auth service...

REM Save current directory and navigate to API project
pushd "!API_PROJECT!"

REM Create timestamp for migration name
for /f "tokens=1-4 delims=/ " %%a in ("%date%") do (
    for /f "tokens=1-3 delims=:." %%e in ("%time%") do (
        set TIMESTAMP=%%d%%b%%c_%%e%%f%%g
    )
)
set TIMESTAMP=!TIMESTAMP: =0!
set MIGRATION_NAME=Initial_Migration_!TIMESTAMP!

REM Add initial migration
dotnet ef migrations add "!MIGRATION_NAME!" --project "..\Auth.Infrastructure" --startup-project "." --context "AuthDbContext" --output-dir "Migrations" --verbose

if !errorlevel! equ 0 (
    echo Migration created successfully for Auth service
) else (
    echo Failed to create migration for Auth service
)

popd

:process_catalog
REM Process Catalog Service
echo.
echo Processing Catalog Service...
set API_PROJECT=%BASE_DIR%\Catalog\Catalog.Api
set INFRASTRUCTURE_PROJECT=%BASE_DIR%\Catalog\Catalog.Infrastructure

if not exist "!API_PROJECT!" (
    echo API project not found: !API_PROJECT!
    goto :process_logger
)

if not exist "!INFRASTRUCTURE_PROJECT!" (
    echo Infrastructure project not found: !INFRASTRUCTURE_PROJECT!
    goto :process_logger
)

REM Check if migrations folder exists and has files
set MIGRATIONS_DIR=!INFRASTRUCTURE_PROJECT!\Migrations

if exist "!MIGRATIONS_DIR!" (
    dir /b "!MIGRATIONS_DIR!\*.cs" 2>nul | findstr /v "ContextModelSnapshot.cs" >nul
    if not errorlevel 1 (
        echo Migrations already exist for Catalog service. Skipping...
        goto :process_logger
    )
)

echo Creating initial migration for Catalog service...

REM Save current directory and navigate to API project
pushd "!API_PROJECT!"

REM Create timestamp for migration name
for /f "tokens=1-4 delims=/ " %%a in ("%date%") do (
    for /f "tokens=1-3 delims=:." %%e in ("%time%") do (
        set TIMESTAMP=%%d%%b%%c_%%e%%f%%g
    )
)
set TIMESTAMP=!TIMESTAMP: =0!
set MIGRATION_NAME=Initial_Migration_!TIMESTAMP!

REM Add initial migration (Catalog uses custom factory)
dotnet ef migrations add "!MIGRATION_NAME!" --project "..\Catalog.Infrastructure" --startup-project "." --output-dir "Migrations" --verbose

if !errorlevel! equ 0 (
    echo Migration created successfully for Catalog service
) else (
    echo Failed to create migration for Catalog service
)

popd

:process_logger
REM Process Logger Service
echo.
echo Processing Logger Service...
set API_PROJECT=%BASE_DIR%\Logger\Logger.Api
set INFRASTRUCTURE_PROJECT=%BASE_DIR%\Logger\Logger.Infrastructure

if not exist "!API_PROJECT!" (
    echo API project not found: !API_PROJECT!
    goto :finish
)

if not exist "!INFRASTRUCTURE_PROJECT!" (
    echo Infrastructure project not found: !INFRASTRUCTURE_PROJECT!
    goto :finish
)

REM Check if migrations folder exists and has files
set MIGRATIONS_DIR=!INFRASTRUCTURE_PROJECT!\Migrations

if exist "!MIGRATIONS_DIR!" (
    dir /b "!MIGRATIONS_DIR!\*.cs" 2>nul | findstr /v "ContextModelSnapshot.cs" >nul
    if not errorlevel 1 (
        echo Migrations already exist for Logger service. Skipping...
        goto :finish
    )
)

echo Creating initial migration for Logger service...

REM Save current directory and navigate to API project
pushd "!API_PROJECT!"

REM Create timestamp for migration name
for /f "tokens=1-4 delims=/ " %%a in ("%date%") do (
    for /f "tokens=1-3 delims=:." %%e in ("%time%") do (
        set TIMESTAMP=%%d%%b%%c_%%e%%f%%g
    )
)
set TIMESTAMP=!TIMESTAMP: =0!
set MIGRATION_NAME=Initial_Migration_!TIMESTAMP!

REM Add initial migration
dotnet ef migrations add "!MIGRATION_NAME!" --project "..\Logger.Infrastructure" --startup-project "." --context "LoggerDbContext" --output-dir "Migrations" --verbose

if !errorlevel! equ 0 (
    echo Migration created successfully for Logger service
) else (
    echo Failed to create migration for Logger service
)

popd

:finish
echo.
echo Migration setup completed!
echo Run 'docker compose up --build' to start the application with automatic database setup.

echo.
echo Press any key to continue...
pause >nul
