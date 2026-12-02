#!/bin/bash
set -e

echo "Setting up Zadon Estates local dev environment..."

# Check prerequisites
command -v docker >/dev/null 2>&1 || { echo "Docker is required"; exit 1; }
command -v dotnet >/dev/null 2>&1 || { echo ".NET 9 SDK is required"; exit 1; }
command -v node >/dev/null 2>&1 || { echo "Node.js is required"; exit 1; }

# Copy env file if not exists
if [ ! -f .env.local ]; then
  cp .env.local.example .env.local
  echo "Created .env.local from template"
fi

# Start Docker services
echo "Starting Docker services..."
docker compose up -d postgres redis meilisearch azurite
echo "Waiting for services to be healthy..."
docker compose wait postgres

# Run migrations
echo "Running database migrations..."
cd api && dotnet ef database update --project src/Shared/ZadonEstates.Shared.Infrastructure --startup-project src/Host/ZadonEstates.Api || echo "Migrations not yet configured (Sprint 1)"
cd ..

echo "Dev environment ready!"
echo ""
echo "Services:"
echo "  API:          http://localhost:5001"
echo "  API Swagger:  http://localhost:5001/swagger"
echo "  Meilisearch:  http://localhost:7700"
echo "  Azurite:      http://localhost:10000"
echo ""
echo "To start the API:"
echo "  cd api && dotnet run --project src/Host/ZadonEstates.Api"
