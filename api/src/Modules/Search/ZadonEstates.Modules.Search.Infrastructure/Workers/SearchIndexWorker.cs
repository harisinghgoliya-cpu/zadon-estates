using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Search.Application.Abstractions;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Search.Infrastructure.Workers;

/// <summary>
/// Polls the shared outbox every 30 seconds and processes listing index events.
/// SRC-R06: index updated within background worker poll cycle (30s max).
/// GEN-ARC-07: side effects go through outbox + background worker.
/// </summary>
internal sealed partial class SearchIndexWorker(
    IServiceProvider sp,
    ILogger<SearchIndexWorker> logger) : BackgroundService
{
    [LoggerMessage(Level = LogLevel.Information, Message = "SearchIndexWorker started.")]
    private static partial void LogStarted(ILogger logger);

    [LoggerMessage(Level = LogLevel.Error, Message = "SearchIndexWorker batch failed.")]
    private static partial void LogBatchFailed(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "SearchIndexWorker processing {Count} outbox messages.")]
    private static partial void LogProcessing(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Outbox message processing failed. EventType={EventType} RetryCount={Retry}")]
    private static partial void LogMessageFailed(ILogger logger, string eventType, int retry);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        LogStarted(logger);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                LogBatchFailed(logger, ex);
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        await using var scope = sp.CreateAsyncScope();
        var outboxDb = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var indexService = scope.ServiceProvider.GetRequiredService<ISearchIndexService>();

        var messages = await outboxDb.OutboxMessages
            .Where(m => m.ProcessedAt == null && m.RetryCount < 3
                && (m.EventType == "listing.activated"
                    || m.EventType == "listing.deactivated"
                    || m.EventType == "listing.deleted"))
            .OrderBy(m => m.CreatedAt)
            .Take(50)
            .ToListAsync(ct);

        if (messages.Count == 0)
        {
            return;
        }

        LogProcessing(logger, messages.Count);

        foreach (var msg in messages)
        {
            try
            {
                if (msg.EventType == "listing.activated")
                {
                    var doc = JsonSerializer.Deserialize<ListingSearchDocument>(msg.Payload)!;
                    await indexService.IndexListingAsync(doc, ct);
                }
                else
                {
                    // listing.deactivated | listing.deleted: remove from index
                    var payload = JsonSerializer.Deserialize<JsonElement>(msg.Payload);
                    var idStr = payload.GetProperty("listingId").GetString()!;
                    var id = Guid.Parse(idStr);
                    await indexService.RemoveListingAsync(id, ct);
                }

                msg.ProcessedAt = DateTimeOffset.UtcNow;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                msg.RetryCount++;
                msg.Error = ex.Message[..Math.Min(ex.Message.Length, 2000)];
                LogMessageFailed(logger, msg.EventType, msg.RetryCount);
            }
        }

        await outboxDb.SaveChangesAsync(ct);
    }
}
