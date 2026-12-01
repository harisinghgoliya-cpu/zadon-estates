# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ZadonEstates.sln", "."]
COPY ["src/Host/ZadonEstates.Api/ZadonEstates.Api.csproj", "src/Host/ZadonEstates.Api/"]
# Shared projects
COPY ["src/Shared/ZadonEstates.Shared.Domain/ZadonEstates.Shared.Domain.csproj", "src/Shared/ZadonEstates.Shared.Domain/"]
COPY ["src/Shared/ZadonEstates.Shared.Application/ZadonEstates.Shared.Application.csproj", "src/Shared/ZadonEstates.Shared.Application/"]
COPY ["src/Shared/ZadonEstates.Shared.Infrastructure/ZadonEstates.Shared.Infrastructure.csproj", "src/Shared/ZadonEstates.Shared.Infrastructure/"]
# Identity module
COPY ["src/Modules/Identity/ZadonEstates.Modules.Identity.Domain/ZadonEstates.Modules.Identity.Domain.csproj", "src/Modules/Identity/ZadonEstates.Modules.Identity.Domain/"]
COPY ["src/Modules/Identity/ZadonEstates.Modules.Identity.Application/ZadonEstates.Modules.Identity.Application.csproj", "src/Modules/Identity/ZadonEstates.Modules.Identity.Application/"]
COPY ["src/Modules/Identity/ZadonEstates.Modules.Identity.Infrastructure/ZadonEstates.Modules.Identity.Infrastructure.csproj", "src/Modules/Identity/ZadonEstates.Modules.Identity.Infrastructure/"]
COPY ["src/Modules/Identity/ZadonEstates.Modules.Identity.Api/ZadonEstates.Modules.Identity.Api.csproj", "src/Modules/Identity/ZadonEstates.Modules.Identity.Api/"]
# Listings module
COPY ["src/Modules/Listings/ZadonEstates.Modules.Listings.Domain/ZadonEstates.Modules.Listings.Domain.csproj", "src/Modules/Listings/ZadonEstates.Modules.Listings.Domain/"]
COPY ["src/Modules/Listings/ZadonEstates.Modules.Listings.Application/ZadonEstates.Modules.Listings.Application.csproj", "src/Modules/Listings/ZadonEstates.Modules.Listings.Application/"]
COPY ["src/Modules/Listings/ZadonEstates.Modules.Listings.Infrastructure/ZadonEstates.Modules.Listings.Infrastructure.csproj", "src/Modules/Listings/ZadonEstates.Modules.Listings.Infrastructure/"]
COPY ["src/Modules/Listings/ZadonEstates.Modules.Listings.Api/ZadonEstates.Modules.Listings.Api.csproj", "src/Modules/Listings/ZadonEstates.Modules.Listings.Api/"]
# Search module
COPY ["src/Modules/Search/ZadonEstates.Modules.Search.Domain/ZadonEstates.Modules.Search.Domain.csproj", "src/Modules/Search/ZadonEstates.Modules.Search.Domain/"]
COPY ["src/Modules/Search/ZadonEstates.Modules.Search.Application/ZadonEstates.Modules.Search.Application.csproj", "src/Modules/Search/ZadonEstates.Modules.Search.Application/"]
COPY ["src/Modules/Search/ZadonEstates.Modules.Search.Infrastructure/ZadonEstates.Modules.Search.Infrastructure.csproj", "src/Modules/Search/ZadonEstates.Modules.Search.Infrastructure/"]
COPY ["src/Modules/Search/ZadonEstates.Modules.Search.Api/ZadonEstates.Modules.Search.Api.csproj", "src/Modules/Search/ZadonEstates.Modules.Search.Api/"]
# Leads module
COPY ["src/Modules/Leads/ZadonEstates.Modules.Leads.Domain/ZadonEstates.Modules.Leads.Domain.csproj", "src/Modules/Leads/ZadonEstates.Modules.Leads.Domain/"]
COPY ["src/Modules/Leads/ZadonEstates.Modules.Leads.Application/ZadonEstates.Modules.Leads.Application.csproj", "src/Modules/Leads/ZadonEstates.Modules.Leads.Application/"]
COPY ["src/Modules/Leads/ZadonEstates.Modules.Leads.Infrastructure/ZadonEstates.Modules.Leads.Infrastructure.csproj", "src/Modules/Leads/ZadonEstates.Modules.Leads.Infrastructure/"]
COPY ["src/Modules/Leads/ZadonEstates.Modules.Leads.Api/ZadonEstates.Modules.Leads.Api.csproj", "src/Modules/Leads/ZadonEstates.Modules.Leads.Api/"]
# Verification module
COPY ["src/Modules/Verification/ZadonEstates.Modules.Verification.Domain/ZadonEstates.Modules.Verification.Domain.csproj", "src/Modules/Verification/ZadonEstates.Modules.Verification.Domain/"]
COPY ["src/Modules/Verification/ZadonEstates.Modules.Verification.Application/ZadonEstates.Modules.Verification.Application.csproj", "src/Modules/Verification/ZadonEstates.Modules.Verification.Application/"]
COPY ["src/Modules/Verification/ZadonEstates.Modules.Verification.Infrastructure/ZadonEstates.Modules.Verification.Infrastructure.csproj", "src/Modules/Verification/ZadonEstates.Modules.Verification.Infrastructure/"]
COPY ["src/Modules/Verification/ZadonEstates.Modules.Verification.Api/ZadonEstates.Modules.Verification.Api.csproj", "src/Modules/Verification/ZadonEstates.Modules.Verification.Api/"]
# Payments module
COPY ["src/Modules/Payments/ZadonEstates.Modules.Payments.Domain/ZadonEstates.Modules.Payments.Domain.csproj", "src/Modules/Payments/ZadonEstates.Modules.Payments.Domain/"]
COPY ["src/Modules/Payments/ZadonEstates.Modules.Payments.Application/ZadonEstates.Modules.Payments.Application.csproj", "src/Modules/Payments/ZadonEstates.Modules.Payments.Application/"]
COPY ["src/Modules/Payments/ZadonEstates.Modules.Payments.Infrastructure/ZadonEstates.Modules.Payments.Infrastructure.csproj", "src/Modules/Payments/ZadonEstates.Modules.Payments.Infrastructure/"]
COPY ["src/Modules/Payments/ZadonEstates.Modules.Payments.Api/ZadonEstates.Modules.Payments.Api.csproj", "src/Modules/Payments/ZadonEstates.Modules.Payments.Api/"]
# Notifications module
COPY ["src/Modules/Notifications/ZadonEstates.Modules.Notifications.Domain/ZadonEstates.Modules.Notifications.Domain.csproj", "src/Modules/Notifications/ZadonEstates.Modules.Notifications.Domain/"]
COPY ["src/Modules/Notifications/ZadonEstates.Modules.Notifications.Application/ZadonEstates.Modules.Notifications.Application.csproj", "src/Modules/Notifications/ZadonEstates.Modules.Notifications.Application/"]
COPY ["src/Modules/Notifications/ZadonEstates.Modules.Notifications.Infrastructure/ZadonEstates.Modules.Notifications.Infrastructure.csproj", "src/Modules/Notifications/ZadonEstates.Modules.Notifications.Infrastructure/"]
COPY ["src/Modules/Notifications/ZadonEstates.Modules.Notifications.Api/ZadonEstates.Modules.Notifications.Api.csproj", "src/Modules/Notifications/ZadonEstates.Modules.Notifications.Api/"]
# Admin module
COPY ["src/Modules/Admin/ZadonEstates.Modules.Admin.Domain/ZadonEstates.Modules.Admin.Domain.csproj", "src/Modules/Admin/ZadonEstates.Modules.Admin.Domain/"]
COPY ["src/Modules/Admin/ZadonEstates.Modules.Admin.Application/ZadonEstates.Modules.Admin.Application.csproj", "src/Modules/Admin/ZadonEstates.Modules.Admin.Application/"]
COPY ["src/Modules/Admin/ZadonEstates.Modules.Admin.Infrastructure/ZadonEstates.Modules.Admin.Infrastructure.csproj", "src/Modules/Admin/ZadonEstates.Modules.Admin.Infrastructure/"]
COPY ["src/Modules/Admin/ZadonEstates.Modules.Admin.Api/ZadonEstates.Modules.Admin.Api.csproj", "src/Modules/Admin/ZadonEstates.Modules.Admin.Api/"]
RUN dotnet restore ZadonEstates.sln
COPY . .
RUN dotnet build ZadonEstates.sln -c Release --no-restore
RUN dotnet publish src/Host/ZadonEstates.Api/ZadonEstates.Api.csproj -c Release -o /app/publish --no-build

# Development stage (for docker compose)
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS development
WORKDIR /app
COPY --from=build /src .
EXPOSE 5001
ENTRYPOINT ["dotnet", "watch", "--project", "src/Host/ZadonEstates.Api", "run", "--urls", "http://+:5001"]

# Production stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS production
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "ZadonEstates.Api.dll"]
