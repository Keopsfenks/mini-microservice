# Mini-Microservice - Database Migration Setup Script (PowerShell)
# Bu script tüm servislerin migration dosyalarını oluşturur

Write-Host "🚀 Mini-Microservice - Database Migration Setup" -ForegroundColor Blue
Write-Host "==========================================" -ForegroundColor Blue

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

# Check if .NET CLI is available
try {
    $dotnetVersion = dotnet --version
    Write-Success ".NET CLI found (Version: $dotnetVersion)"
}
catch {
    Write-Error ".NET CLI not found. Please install .NET 9.0 SDK."
    exit 1
}

# Base directory
$BaseDir = "src\backend\Services"

# Services to process
$Services = @("Auth", "Catalog", "Logger")

Write-Info "Creating database migrations for all services..."

foreach ($Service in $Services) {
    Write-Host ""
    Write-Info "Processing $Service Service..."
    
    $ApiProject = "$BaseDir\$Service\$Service.Api"
    $InfrastructureProject = "$BaseDir\$Service\$Service.Infrastructure"
    
    if (-not (Test-Path $ApiProject)) {
        Write-Error "API project not found: $ApiProject"
        continue
    }
    
    if (-not (Test-Path $InfrastructureProject)) {
        Write-Error "Infrastructure project not found: $InfrastructureProject"
        continue
    }
    
    # Check if migrations folder exists and has files
    $MigrationsDir = "$InfrastructureProject\Migrations"
    
    if ((Test-Path $MigrationsDir) -and ((Get-ChildItem $MigrationsDir).Count -gt 0)) {
        Write-Warning "Migrations already exist for $Service service. Skipping..."
        continue
    }
    
    Write-Info "Creating initial migration for $Service service..."
    
    # Save current location
    $CurrentLocation = Get-Location
    
    # Navigate to API project directory
    try {
        Set-Location $ApiProject
        
        # Create timestamp for migration name
        $Timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
        $MigrationName = "Initial_Migration_$Timestamp"
        
        # Add initial migration
        $migrationResult = dotnet ef migrations add $MigrationName `
            --project "..\$Service.Infrastructure" `
            --startup-project "." `
            --context "$($Service)DbContext" `
            --output-dir "Migrations" `
            --verbose
        
        if ($LASTEXITCODE -eq 0) {
            Write-Success "Migration created successfully for $Service service"
        }
        else {
            Write-Error "Failed to create migration for $Service service"
            Write-Host "Error details: $migrationResult" -ForegroundColor Red
        }
    }
    catch {
        Write-Error "Exception occurred while creating migration for $Service service: $($_.Exception.Message)"
    }
    finally {
        # Return to original location
        Set-Location $CurrentLocation
    }
}

Write-Host ""
Write-Info "Migration setup completed!"
Write-Info "Run 'docker compose up --build' to start the application with automatic database setup."

# Pause to allow user to see the results
Write-Host ""
Write-Host "Press any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
