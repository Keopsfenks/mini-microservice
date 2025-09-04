#!/bin/bash

# Mini-Microservice - Database Migration Setup Script
# Bu script tüm servislerin migration dosyalarını oluşturur

echo "🚀 Mini-Microservice - Database Migration Setup"
echo "=========================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Function to print colored output
print_info() {
    echo -e "${BLUE}ℹ️  $1${NC}"
}

print_success() {
    echo -e "${GREEN}✅ $1${NC}"
}

print_warning() {
    echo -e "${YELLOW}⚠️  $1${NC}"
}

print_error() {
    echo -e "${RED}❌ $1${NC}"
}

# Check if .NET CLI is available
if ! command -v dotnet &> /dev/null; then
    print_error ".NET CLI not found. Please install .NET 9.0 SDK."
    exit 1
fi

DOTNET_VERSION=$(dotnet --version)
print_success ".NET CLI found (Version: $DOTNET_VERSION)"

# Base directory
BASE_DIR="src/backend/Services"

# Services to process
SERVICES=("Auth" "Catalog" "Logger")

print_info "Creating database migrations for all services..."

for SERVICE in "${SERVICES[@]}"; do
    echo ""
    print_info "Processing $SERVICE Service..."
    
    API_PROJECT="$BASE_DIR/$SERVICE/$SERVICE.Api"
    INFRASTRUCTURE_PROJECT="$BASE_DIR/$SERVICE/$SERVICE.Infrastructure"
    
    if [ ! -d "$API_PROJECT" ]; then
        print_error "API project not found: $API_PROJECT"
        continue
    fi
    
    if [ ! -d "$INFRASTRUCTURE_PROJECT" ]; then
        print_error "Infrastructure project not found: $INFRASTRUCTURE_PROJECT"
        continue
    fi
    
    # Check if migrations folder exists and has files
    MIGRATIONS_DIR="$INFRASTRUCTURE_PROJECT/Migrations"
    
    if [ -d "$MIGRATIONS_DIR" ] && [ "$(ls -A $MIGRATIONS_DIR 2>/dev/null)" ]; then
        print_warning "Migrations already exist for $SERVICE service. Skipping..."
        continue
    fi
    
    print_info "Creating initial migration for $SERVICE service..."
    
    # Save current directory
    CURRENT_DIR=$(pwd)
    
    # Navigate to API project directory
    cd "$API_PROJECT" || {
        print_error "Failed to navigate to $API_PROJECT"
        continue
    }
    
    # Create timestamp for migration name
    TIMESTAMP=$(date +%Y%m%d_%H%M%S)
    MIGRATION_NAME="Initial_Migration_$TIMESTAMP"
    
    # Add initial migration
    dotnet ef migrations add "$MIGRATION_NAME" \
        --project "../$SERVICE.Infrastructure" \
        --startup-project "." \
        --context "${SERVICE}DbContext" \
        --output-dir "Migrations" \
        --verbose
    
    if [ $? -eq 0 ]; then
        print_success "Migration created successfully for $SERVICE service"
    else
        print_error "Failed to create migration for $SERVICE service"
    fi
    
    # Return to original directory
    cd "$CURRENT_DIR"
done

echo ""
print_info "Migration setup completed!"
print_info "Run 'docker compose up --build' to start the application with automatic database setup."

# Pause for user to see results (optional)
echo ""
echo -e "${BLUE}Press Enter to continue...${NC}"
read
