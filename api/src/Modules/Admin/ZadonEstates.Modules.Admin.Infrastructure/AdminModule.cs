// appsettings keys required by this module:
// "ConnectionStrings:DefaultConnection" — Postgres connection string (shared with other modules)
//
// No additional module-specific appsettings keys are needed for core Admin functionality.

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Modules.Admin.Application.Commands.CreateLocality;
using ZadonEstates.Modules.Admin.Infrastructure.Persistence;
using ZadonEstates.Modules.Admin.Infrastructure.Services;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Infrastructure.Audit;

namespace ZadonEstates.Modules.Admin.Infrastructure;

public static class AdminModule
{
    public static IServiceCollection AddAdminModule(this IServiceCollection services, IConfiguration config)
    {
        // EF Core — admin schema (GEN-ARC-03)
        services.AddDbContext<AdminDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_admin", "admin")));

        // IAdminDbContext used by Application handlers
        services.AddScoped<IAdminDbContext>(sp => sp.GetRequiredService<AdminDbContext>());

        // EF Core — audit schema (AUD-01, AUD-06)
        // Note: AuditDbContext may already be registered; EF DI handles duplicate registrations.
        services.AddDbContext<AuditDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // Audit writer (AUD-01, AUD-05) — shared implementation
        services.AddScoped<IAuditWriter, AuditWriter>();

        // ILocalityFacade — resolves SRC-R09 (consumed by Search module via DI)
        services.AddScoped<ILocalityFacade, LocalityFacadeImpl>();

        // Cross-schema read store — dashboard stats and pending listings (ADM-R07, ADM-R03)
        services.AddScoped<IAdminReadStore, AdminReadStore>();

        // Authorization policy — ADM-R01
        services.AddAuthorization(opt =>
            opt.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")));

        // MediatR handlers from the Application layer assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateLocalityCommand).Assembly));

        // FluentValidation validators from the Application layer
        services.AddValidatorsFromAssembly(typeof(CreateLocalityCommandValidator).Assembly);

        // Validation pipeline behaviour (runs validators before every handler)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        return services;
    }
}
