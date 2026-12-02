.PHONY: dev up down api web admin mobile test

dev: up
	@echo "Starting development services..."

up:
	docker compose up -d

down:
	docker compose down

api:
	cd api && dotnet run --project src/Host/ZadonEstates.Api --urls http://localhost:5001

web:
	cd web && npm run dev

admin:
	cd admin && npm run dev

mobile:
	cd mobile && npx expo start

test-api:
	cd api && dotnet test ZadonEstates.sln

test-web:
	cd web && npm test

lint-api:
	cd api && dotnet format ZadonEstates.sln --verify-no-changes

lint-web:
	cd web && npm run lint

lint-admin:
	cd admin && npm run lint

lint-mobile:
	cd mobile && npm run lint

setup:
	./scripts/setup-dev.sh
