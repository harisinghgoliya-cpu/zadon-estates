using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Modules.Notifications.Application.Queries.GetMyNotifications;
using ZadonEstates.Modules.Notifications.Infrastructure.Configuration;
using ZadonEstates.Modules.Notifications.Infrastructure.Persistence;
using ZadonEstates.Modules.Notifications.Infrastructure.Persistence.Repositories;
using ZadonEstates.Modules.Notifications.Infrastructure.Services;
using ZadonEstates.Modules.Notifications.Infrastructure.Workers;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Notifications.Infrastructure;

/// <summary>
/// Registers all Notifications module services.
/// Do NOT modify Program.cs; call services.AddNotificationsModule(config) from the host startup.
///
/// Required appsettings keys:
///   "Notifications:RetentionDays" (int, default 90) — NTF-R05
///   "ConnectionStrings:DefaultConnection"            — Postgres connection string
/// </summary>
public static class NotificationsModule
{
    public static IServiceCollection AddNotificationsModule(
        this IServiceCollection services, IConfiguration config)
    {
        // Options — NTF-R05: RetentionDays bound from "Notifications" section
        services.Configure<NotificationsOptions>(
            config.GetSection(NotificationsOptions.SectionName));

        // EF Core — notifications schema (GEN-ARC-03)
        services.AddDbContext<NotificationsDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_notifications", "notifications")));

        // EF Core — shared outbox (GEN-ARC-07): worker polls outbox_messages
        // OutboxDbContext may already be registered by another module; EF DI handles duplicates.
        services.AddDbContext<OutboxDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_outbox", "outbox")));

        // Repositories
        services.AddScoped<INotificationsRepository, NotificationsRepository>();
        services.AddScoped<IDeviceTokenRepository, DeviceTokenRepository>();

        // Push sender — provider selected from config (NTF-R01)
        var pushProvider = config["Notifications:PushProvider"] ?? "Console";
        if (pushProvider == "Expo")
        {
            services.AddHttpClient<IPushSender, ExpoPushSender>();
        }
        else
        {
            services.AddScoped<IPushSender, ConsolePushSender>();
        }

        // MediatR handlers from Application layer assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(GetMyNotificationsQuery).Assembly));

        // FluentValidation validators (none for Sprint 7, but wired for future use)
        services.AddValidatorsFromAssembly(typeof(GetMyNotificationsQuery).Assembly,
            includeInternalTypes: true);

        // Validation pipeline behaviour
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        // Background worker — NTF-R01, NTF-R06: processes outbox events every 10s
        services.AddHostedService<NotificationsWorker>();

        return services;
    }
}
