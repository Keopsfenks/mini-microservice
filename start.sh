#!/bin/bash

# Mini-Microservice - Quick Start Script

echo ""
echo "🚀 Mini-Microservice - Quick Start"
echo "==============================="
echo ""

echo "Checking migration status..."
chmod +x check-migrations.sh
./check-migrations.sh

echo ""
echo "Starting Docker containers..."
docker compose up --build
