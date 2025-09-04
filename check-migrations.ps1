# Pre-Start Migration Check Script (PowerShell)
# Bu script Docker başlamadan önce migration'ların hazır olup olmadığını kontrol eder

Write-Host "🔍 Mini-Microservice - Pre-Start Migration Check" -ForegroundColor Blue
Write-Host "=============================================" -ForegroundColor Blue

# Function to print colored output
function Write-Info {
    param($Message)
    Write-Host "ℹ️  $Message" -ForegroundColor Cyan
}

function Write-Success {
    param($Message)
    Write-Host "✅ $Message" -ForegroundColor Green
}

function Write-Warning {
    param($Message)
    Write-Host "⚠️  $Message" -ForegroundColor Yellow
}

function Write-Error {
    param($Message)
    Write-Host "❌ $Message" -ForegroundColor Red
}

# Base directory
$BaseDir = "src\backend\Services"

# Services to check
$Services = @("Auth", "Catalog", "Logger")

$AllMigrationsReady = $true

Write-Info "Checking migration status for all services..."

foreach ($Service in $Services) {
    Write-Host ""
    Write-Info "Checking $Service Service..."
    
    $InfrastructureProject = "$BaseDir\$Service\$Service.Infrastructure"
    $MigrationsDir = "$InfrastructureProject\Migrations"
    
    if (-not (Test-Path $InfrastructureProject)) {
        Write-Error "Infrastructure project not found: $InfrastructureProject"
        $AllMigrationsReady = $false
        continue
    }
    
    if (-not (Test-Path $MigrationsDir)) {
        Write-Warning "Migrations folder not found for $Service service: $MigrationsDir"
        Write-Info "Migration needs to be created for $Service service"
        $AllMigrationsReady = $false
        continue
    }
    
    $MigrationFiles = Get-ChildItem $MigrationsDir -Filter "*.cs" | Where-Object { $_.Name -ne "ContextModelSnapshot.cs" }
    
    if ($MigrationFiles.Count -eq 0) {
        Write-Warning "No migration files found for $Service service"
        Write-Info "Migration needs to be created for $Service service"
        $AllMigrationsReady = $false
    }
    else {
        Write-Success "$Service service has $($MigrationFiles.Count) migration file(s)"
        foreach ($file in $MigrationFiles) {
            Write-Host "  📄 $($file.Name)" -ForegroundColor Gray
        }
    }
}

Write-Host ""
Write-Host "================================" -ForegroundColor Blue

if ($AllMigrationsReady) {
    Write-Success "All services have migrations ready!"
    Write-Info "You can now run: docker compose up --build"
}
else {
    Write-Warning "Some services are missing migrations!"
    Write-Info "Run the migration setup script first:"
    Write-Host "  .\setup-migrations.ps1" -ForegroundColor Yellow
    Write-Host ""
    Write-Info "Or create migrations manually for each service:"
    foreach ($Service in $Services) {
        $MigrationsDir = "$BaseDir\$Service\$Service.Infrastructure\Migrations"
        if (-not (Test-Path $MigrationsDir) -or ((Get-ChildItem $MigrationsDir -Filter "*.cs" | Where-Object { $_.Name -ne "ContextModelSnapshot.cs" }).Count -eq 0)) {
            Write-Host "  cd $BaseDir\$Service\$Service.Api" -ForegroundColor Yellow
            Write-Host "  dotnet ef migrations add InitialMigration --project ..\$Service.Infrastructure" -ForegroundColor Yellow
            Write-Host ""
        }
    }
}

Write-Host ""
Write-Host "Press any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
