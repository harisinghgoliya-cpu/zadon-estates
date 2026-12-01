// appsettings keys required by this module:
//   "ConnectionStrings:DefaultConnection"  — reused from Identity/Listings (Postgres connection string)
//   "Leads:ExpiryDays"                     — LDS-R06: lead expiry days (default 30, never hardcoded per GEN-ARC-08)

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Modules.Leads.Application.Commands.CreateLead;
using ZadonEstates.Modules.Leads.Infrastructure.Persistence;
using ZadonEstates.Modules.Leads.Infrastructure.Persistence.Repositories;
using ZadonEstates.Modules.Leads.Infrastructure.Services;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Application.Outbox;
using ZadonEstates.Shared.Infrastructure.Audit;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Leads.Infrastructure;

public static class LeadsModule
{
    public static IServiceCollection AddLeadsModule(this IServiceCollection services, IConfiguration config)
    {
        // EF Core — leads schema (GEN-ARC-03)
        services.AddDbContext<LeadsDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_leads", "leads")));

        // Read-only facade DbContext — ListingsReadDbContext queries listings.listings (GEN-ARC-05 exception)
        // Factory registration so each handler call gets a fresh short-lived context
        services.AddDbContextFactory<ListingsReadDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // EF Core — audit schema (AUD-01, AUD-06)
        services.AddDbContext<AuditDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // EF Core — shared outbox schema (GEN-ARC-07)
        services.AddDbContext<OutboxDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_outbox", "outbox")));

        // Repositories
        services.AddScoped<ILeadRepository, LeadRepository>();

        // Cross-module read facade (GEN-ARC-05 exception: same DB, read-only)
        services.AddScoped<IListingsReadFacade, ListingsReadFacade>();

        // Unit of work — coordinates LeadsDbContext + AuditDbContext + OutboxDbContext (AUD-06, GEN-ARC-07)
        services.AddScoped<ILeadsUnitOfWork, LeadsUnitOfWork>();

        // Audit writer (AUD-01, AUD-05)
        services.AddScoped<IAuditWriter, AuditWriter>();

        // Outbox writer — stages events into shared outbox within same transaction (GEN-ARC-07)
        services.AddScoped<IOutboxWriter, OutboxWriter>();

        // MediatR handlers from the Application layer assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreateLeadCommand).Assembly));

        // FluentValidation validators from the Application layer
        services.AddValidatorsFromAssembly(typeof(CreateLeadCommandValidator).Assembly);

        // Validation pipeline behaviour (runs validators before every handler)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        return services;
    }
}
