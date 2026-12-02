using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.Commands.CreateListing;
using ZadonEstates.Modules.Listings.Infrastructure.Persistence;
using ZadonEstates.Modules.Listings.Infrastructure.Persistence.Repositories;
using ZadonEstates.Modules.Listings.Infrastructure.Services;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Application.Coordinates;
using ZadonEstates.Shared.Application.Outbox;
using ZadonEstates.Shared.Infrastructure.Audit;
using ZadonEstates.Shared.Infrastructure.Coordinates;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Listings.Infrastructure;

public static class ListingsModule
{
    public static IServiceCollection AddListingsModule(this IServiceCollection services, IConfiguration config)
    {
        // EF Core — listings schema (GEN-ARC-03)
        services.AddDbContext<ListingsDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_listings", "listings")));

        // EF Core — read-only cross-schema context for admin.cities boundary check (GEN-ARC-03)
        services.AddDbContext<CityReadDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // EF Core — audit schema (AUD-01, AUD-06)
        // Note: AuditDbContext may already be registered by IdentityModule;
        // adding again is idempotent in EF Core's service container.
        services.AddDbContext<AuditDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // EF Core — shared outbox schema (GEN-ARC-07)
        // SearchModule also registers OutboxDbContext; EF DI handles duplicate registrations.
        services.AddDbContext<OutboxDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_outbox", "outbox")));

        // Repositories
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();

        // Unit of work — coordinates ListingsDbContext + AuditDbContext + OutboxDbContext (AUD-06, GEN-ARC-07)
        services.AddScoped<IListingsUnitOfWork, ListingsUnitOfWork>();

        // Audit writer (AUD-01, AUD-05)
        services.AddScoped<IAuditWriter, AuditWriter>();

        // Outbox writer — stages events into shared outbox within same transaction (GEN-ARC-07)
        services.AddScoped<IOutboxWriter, OutboxWriter>();

        // Photo storage — mock for dev; replace with Azure Blob implementation in production
        services.AddScoped<IPhotoStorageService, MockPhotoStorageService>();

        // Coordinate validation (GEN-VAL-04)
        services.AddSingleton<ICoordinateValidator, HaversineCoordinateValidator>();
        services.AddScoped<ICityBoundaryService, CityBoundaryService>();

        // MediatR handlers from the Application layer assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateListingCommand).Assembly));

        // FluentValidation validators from the Application layer
        services.AddValidatorsFromAssembly(typeof(CreateListingCommandValidator).Assembly);

        // Validation pipeline behaviour (runs validators before every handler)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        return services;
    }
}
