#!/bin/bash

# Pre-Start Migration Check Script
# Bu script Docker başlamadan önce migration'ların hazır olup olmadığını kontrol eder

echo "🔍 Mini-Microservice - Pre-Start Migration Check"
echo "============================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
GRAY='\033[0;37m'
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

# Base directory
BASE_DIR="src/backend/Services"

# Services to check
SERVICES=("Auth" "Catalog" "Logger")

ALL_MIGRATIONS_READY=true

print_info "Checking migration status for all services..."

for SERVICE in "${SERVICES[@]}"; do
    echo ""
    print_info "Checking $SERVICE Service..."
    
    INFRASTRUCTURE_PROJECT="$BASE_DIR/$SERVICE/$SERVICE.Infrastructure"
    MIGRATIONS_DIR="$INFRASTRUCTURE_PROJECT/Migrations"
    
    if [ ! -d "$INFRASTRUCTURE_PROJECT" ]; then
        print_error "Infrastructure project not found: $INFRASTRUCTURE_PROJECT"
        ALL_MIGRATIONS_READY=false
        continue
    fi
    
    if [ ! -d "$MIGRATIONS_DIR" ]; then
        print_warning "Migrations folder not found for $SERVICE service: $MIGRATIONS_DIR"
        print_info "Migration needs to be created for $SERVICE service"
        ALL_MIGRATIONS_READY=false
        continue
    fi
    
    # Count migration files (excluding ContextModelSnapshot.cs)
    MIGRATION_COUNT=$(find "$MIGRATIONS_DIR" -name "*.cs" -not -name "*ContextModelSnapshot.cs" | wc -l)
    
    if [ "$MIGRATION_COUNT" -eq 0 ]; then
        print_warning "No migration files found for $SERVICE service"
        print_info "Migration needs to be created for $SERVICE service"
        ALL_MIGRATIONS_READY=false
    else
        print_success "$SERVICE service has $MIGRATION_COUNT migration file(s)"
        # List migration files
        find "$MIGRATIONS_DIR" -name "*.cs" -not -name "*ContextModelSnapshot.cs" -exec basename {} \; | while read -r file; do
            echo -e "  📄 ${GRAY}$file${NC}"
        done
    fi
done

echo ""
echo -e "${BLUE}================================${NC}"

if [ "$ALL_MIGRATIONS_READY" = true ]; then
    print_success "All services have migrations ready!"
    print_info "You can now run: docker compose up --build"
else
    print_warning "Some services are missing migrations!"
    print_info "Run the migration setup script first:"
    echo -e "  ${YELLOW}./setup-migrations.sh${NC}"
    echo ""
    print_info "Or create migrations manually for each service:"
    for SERVICE in "${SERVICES[@]}"; do
        MIGRATIONS_DIR="$BASE_DIR/$SERVICE/$SERVICE.Infrastructure/Migrations"
        if [ ! -d "$MIGRATIONS_DIR" ] || [ "$(find "$MIGRATIONS_DIR" -name "*.cs" -not -name "*ContextModelSnapshot.cs" | wc -l)" -eq 0 ]; then
            echo -e "  ${YELLOW}cd $BASE_DIR/$SERVICE/$SERVICE.Api${NC}"
            echo -e "  ${YELLOW}dotnet ef migrations add InitialMigration --project ../$SERVICE.Infrastructure${NC}"
            echo ""
        fi
    done
fi

echo ""
echo -e "${BLUE}Press Enter to continue...${NC}"
read
