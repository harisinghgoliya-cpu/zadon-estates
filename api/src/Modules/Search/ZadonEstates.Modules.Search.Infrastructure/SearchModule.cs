using FluentValidation;
using Meilisearch;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Search.Application.Abstractions;
using ZadonEstates.Modules.Search.Application.Queries.SearchListings;
using ZadonEstates.Modules.Search.Infrastructure.Services;
using ZadonEstates.Modules.Search.Infrastructure.Workers;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Search.Infrastructure;

public static class SearchModule
{
    public static IServiceCollection AddSearchModule(this IServiceCollection services, IConfiguration config)
    {
        // EF Core — shared outbox schema (GEN-ARC-07)
        // ListingsModule also registers OutboxDbContext; EF DI handles duplicate registrations.
        services.AddDbContext<OutboxDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_outbox", "outbox")));

        // Meilisearch client (singleton — thread-safe HTTP client wrapper)
        var msUrl = config["Meilisearch:Url"] ?? "http://localhost:7700";
        var msKey = config["Meilisearch:ApiKey"] ?? string.Empty;
        services.AddSingleton(new MeilisearchClient(msUrl, msKey));

        // ISearchIndexService — scoped (created per scope in the worker)
        services.AddScoped<ISearchIndexService, MeilisearchIndexService>();

        // Background worker: polls outbox, indexes listings (SRC-R06)
        services.AddHostedService<SearchIndexWorker>();

        // Meilisearch index setup: configure searchable, filterable, sortable attributes on startup
        services.AddHostedService<MeilisearchIndexSetupService>();

        // MediatR handlers from Application layer
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(SearchListingsQuery).Assembly));

        // FluentValidation validators from Application layer
        services.AddValidatorsFromAssembly(typeof(SearchListingsQuery).Assembly);

        // Validation pipeline behaviour (MediatR pipeline)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        return services;
    }
}

/// <summary>
/// Configures Meilisearch index on startup:
/// searchable, filterable and sortable attributes for the listings index.
/// Runs once at app start (idempotent — Meilisearch applies async task internally).
/// </summary>
internal sealed partial class MeilisearchIndexSetupService(
    MeilisearchClient client,
    ILogger<MeilisearchIndexSetupService> logger) : IHostedService
{
    private const string IndexName = "listings";

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Meilisearch index configured. Provider=Meilisearch Operation=IndexSetup Index={Index} Outcome=Queued")]
    private static partial void LogConfigured(ILogger logger, string index);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Meilisearch index setup failed. Provider=Meilisearch Operation=IndexSetup Outcome=Failed")]
    private static partial void LogSetupFailed(ILogger logger, Exception ex);

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            var index = client.Index(IndexName);

            // Searchable attributes: SRC-R03
            await index.UpdateSearchableAttributesAsync(
                ["title", "description", "localityName"],
                cancellationToken);

            // Filterable attributes: SRC-R01, SRC-R02
            await index.UpdateFilterableAttributesAsync(
                ["type", "cityId", "localityId", "status"],
                cancellationToken);

            // Sortable attributes: SRC-R04
            await index.UpdateSortableAttributesAsync(
                ["priceInPaise", "approvedAt", "areaInSqMetres"],
                cancellationToken);

            LogConfigured(logger, IndexName);
        }
        catch (Exception ex)
        {
            // Non-fatal: worker will retry indexing; log and continue startup
            LogSetupFailed(logger, ex);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
