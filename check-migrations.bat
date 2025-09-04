@echo off
setlocal enabledelayedexpansion
REM Pre-Start Migration Check Script (Batch)
REM Bu script Docker başlamadan önce migration'ların hazır olup olmadığını kontrol eder

echo.
echo Mini-Microservice - Pre-Start Migration Check
echo =============================================
echo.

REM Base directory
set BASE_DIR=src\backend\Services

set ALL_MIGRATIONS_READY=1

echo Checking migration status for all services...

REM Check Auth Service
echo.
echo Checking Auth Service...

set INFRASTRUCTURE_PROJECT=%BASE_DIR%\Auth\Auth.Infrastructure
set MIGRATIONS_DIR=!INFRASTRUCTURE_PROJECT!\Migrations

if not exist "!INFRASTRUCTURE_PROJECT!" (
    echo Infrastructure project not found: !INFRASTRUCTURE_PROJECT!
    set ALL_MIGRATIONS_READY=0
    goto :check_catalog
)

if not exist "!MIGRATIONS_DIR!" (
    echo Migrations folder not found for Auth service: !MIGRATIONS_DIR!
    echo Migration needs to be created for Auth service
    set ALL_MIGRATIONS_READY=0
    goto :check_catalog
)

REM Count migration files (excluding ContextModelSnapshot.cs)
set MIGRATION_COUNT=0
if exist "!MIGRATIONS_DIR!\*.cs" (
    for %%F in ("!MIGRATIONS_DIR!\*.cs") do (
        echo %%~nxF | findstr /v "ContextModelSnapshot.cs" >nul
        if not errorlevel 1 (
            set /a MIGRATION_COUNT+=1
        )
    )
)

if !MIGRATION_COUNT! equ 0 (
    echo No migration files found for Auth service
    echo Migration needs to be created for Auth service
    set ALL_MIGRATIONS_READY=0
) else (
    echo Auth service has !MIGRATION_COUNT! migration file(s)
    for %%F in ("!MIGRATIONS_DIR!\*.cs") do (
        echo %%~nxF | findstr /v "ContextModelSnapshot.cs" >nul
        if not errorlevel 1 (
            echo   %%~nxF
        )
    )
)

:check_catalog
REM Check Catalog Service
echo.
echo Checking Catalog Service...

set INFRASTRUCTURE_PROJECT=%BASE_DIR%\Catalog\Catalog.Infrastructure
set MIGRATIONS_DIR=!INFRASTRUCTURE_PROJECT!\Migrations

if not exist "!INFRASTRUCTURE_PROJECT!" (
    echo Infrastructure project not found: !INFRASTRUCTURE_PROJECT!
    set ALL_MIGRATIONS_READY=0
    goto :check_logger
)

if not exist "!MIGRATIONS_DIR!" (
    echo Migrations folder not found for Catalog service: !MIGRATIONS_DIR!
    echo Migration needs to be created for Catalog service
    set ALL_MIGRATIONS_READY=0
    goto :check_logger
)

REM Count migration files (excluding ContextModelSnapshot.cs)
set MIGRATION_COUNT=0
if exist "!MIGRATIONS_DIR!\*.cs" (
    for %%F in ("!MIGRATIONS_DIR!\*.cs") do (
        echo %%~nxF | findstr /v "ContextModelSnapshot.cs" >nul
        if not errorlevel 1 (
            set /a MIGRATION_COUNT+=1
        )
    )
)

if !MIGRATION_COUNT! equ 0 (
    echo No migration files found for Catalog service
    echo Migration needs to be created for Catalog service
    set ALL_MIGRATIONS_READY=0
) else (
    echo Catalog service has !MIGRATION_COUNT! migration file(s)
    for %%F in ("!MIGRATIONS_DIR!\*.cs") do (
        echo %%~nxF | findstr /v "ContextModelSnapshot.cs" >nul
        if not errorlevel 1 (
            echo   %%~nxF
        )
    )
)

:check_logger
REM Check Logger Service
echo.
echo Checking Logger Service...

set INFRASTRUCTURE_PROJECT=%BASE_DIR%\Logger\Logger.Infrastructure
set MIGRATIONS_DIR=!INFRASTRUCTURE_PROJECT!\Migrations

if not exist "!INFRASTRUCTURE_PROJECT!" (
    echo Infrastructure project not found: !INFRASTRUCTURE_PROJECT!
    set ALL_MIGRATIONS_READY=0
    goto :show_results
)

if not exist "!MIGRATIONS_DIR!" (
    echo Migrations folder not found for Logger service: !MIGRATIONS_DIR!
    echo Migration needs to be created for Logger service
    set ALL_MIGRATIONS_READY=0
    goto :show_results
)

REM Count migration files (excluding ContextModelSnapshot.cs)
set MIGRATION_COUNT=0
if exist "!MIGRATIONS_DIR!\*.cs" (
    for %%F in ("!MIGRATIONS_DIR!\*.cs") do (
        echo %%~nxF | findstr /v "ContextModelSnapshot.cs" >nul
        if not errorlevel 1 (
            set /a MIGRATION_COUNT+=1
        )
    )
)

if !MIGRATION_COUNT! equ 0 (
    echo No migration files found for Logger service
    echo Migration needs to be created for Logger service
    set ALL_MIGRATIONS_READY=0
) else (
    echo Logger service has !MIGRATION_COUNT! migration file(s)
    for %%F in ("!MIGRATIONS_DIR!\*.cs") do (
        echo %%~nxF | findstr /v "ContextModelSnapshot.cs" >nul
        if not errorlevel 1 (
            echo   %%~nxF
        )
    )
)

:show_results
echo.
echo ================================

if %ALL_MIGRATIONS_READY% equ 1 (
    echo All services have migrations ready!
    echo You can now run: docker compose up --build
) else (
    echo Some services are missing migrations!
    echo Run the migration setup script first:
    echo   setup-migrations.bat
    echo.
    echo Or create migrations manually for each service:
    echo   cd %BASE_DIR%\Auth\Auth.Api
    echo   dotnet ef migrations add InitialMigration --project ..\Auth.Infrastructure
    echo.
    echo   cd %BASE_DIR%\Catalog\Catalog.Api
    echo   dotnet ef migrations add InitialMigration --project ..\Catalog.Infrastructure
    echo.
    echo   cd %BASE_DIR%\Logger\Logger.Api
    echo   dotnet ef migrations add InitialMigration --project ..\Logger.Infrastructure
)

echo.
echo Press any key to continue...
pause >nul
