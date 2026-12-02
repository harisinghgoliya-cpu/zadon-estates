using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Modules.Notifications.Domain.Entities;
using ZadonEstates.Modules.Notifications.Infrastructure.Configuration;
using ZadonEstates.Modules.Notifications.Infrastructure.Persistence;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Notifications.Infrastructure.Workers;

/// <summary>
/// Background worker that polls outbox every 10s and creates in-app notifications.
/// NTF-R01: notifications go through outbox — never sent in a request handler (GEN-ARC-07).
/// NTF-R06: processes outbox events to trigger notification creation.
/// NTF-R03: templates loaded from DB — no hardcoded text.
/// NTF-R08: no PII in payloads; only IDs and event types.
/// </summary>
internal sealed partial class NotificationsWorker(
    IServiceProvider sp,
    ILogger<NotificationsWorker> logger) : BackgroundService
{
    // Event types this worker handles (NTF-R06)
    private static readonly HashSet<string> HandledEventTypes =
    [
        "lead.created",
        "lead.status_changed",
        "listing.approved",
        "listing.rejected",
        "kyc.submitted",
        "kyc.approved",
        "kyc.rejected",
    ];

    [LoggerMessage(Level = LogLevel.Information, Message = "NotificationsWorker started.")]
    private static partial void LogStarted(ILogger logger);

    [LoggerMessage(Level = LogLevel.Error, Message = "NotificationsWorker batch failed.")]
    private static partial void LogBatchFailed(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "NotificationsWorker processing {Count} outbox messages.")]
    private static partial void LogProcessing(ILogger logger, int count);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Outbox message processing failed. EventType={EventType} RetryCount={Retry}")]
    private static partial void LogMessageFailed(ILogger logger, string eventType, int retry);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Template not found for key {TemplateKey}. Skipping notification.")]
    private static partial void LogTemplateMissing(ILogger logger, string templateKey);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Push dispatch complete. Module=Notifications UserId={UserId} TokenCount={TokenCount}")]
    private static partial void LogPushDispatched(ILogger logger, Guid userId, int tokenCount);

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

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        await using var scope = sp.CreateAsyncScope();
        var outboxDb = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var notificationsDb = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<NotificationsOptions>>().Value;
        var pushSender = scope.ServiceProvider.GetRequiredService<IPushSender>();

        var messages = await outboxDb.OutboxMessages
            .Where(m => m.ProcessedAt == null
                && m.RetryCount < 3
                && HandledEventTypes.Contains(m.EventType))
            .OrderBy(m => m.CreatedAt)
            .Take(50)
            .ToListAsync(ct);

        if (messages.Count == 0)
        {
            return;
        }

        LogProcessing(logger, messages.Count);

        // Load all templates once per batch (NTF-R03)
        var templates = await notificationsDb.NotificationTemplates
            .AsNoTracking()
            .ToListAsync(ct);
        var templateMap = templates.ToDictionary(t => t.Key);

        var now = DateTimeOffset.UtcNow;

        foreach (var msg in messages)
        {
            try
            {
                var notifications = BuildNotifications(
                    msg.EventType, msg.Payload, templateMap, options.RetentionDays, now);

                foreach (var notification in notifications)
                {
                    await notificationsDb.InAppNotifications.AddAsync(notification, ct);

                    // Send push to all registered devices for this user (best-effort, NTF-R01)
                    var tokens = await notificationsDb.DeviceTokens
                        .Where(t => t.UserId == notification.UserId)
                        .Select(t => t.Token)
                        .ToListAsync(ct);

                    foreach (var token in tokens)
                    {
                        await pushSender.SendAsync(token, notification.Title, notification.Body, ct);
                    }

                    // LOG-04: log count only, not token values or message content
                    LogPushDispatched(logger, notification.UserId, tokens.Count);
                }

                msg.ProcessedAt = now;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                msg.RetryCount++;
                msg.Error = ex.Message[..Math.Min(ex.Message.Length, 2000)];
                LogMessageFailed(logger, msg.EventType, msg.RetryCount);
            }
        }

        // Save both outbox state updates and new notifications in one shot
        await outboxDb.SaveChangesAsync(ct);
        await notificationsDb.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Maps an outbox event to one or more InAppNotification instances.
    /// NTF-R08: payload accessed only for recipient user IDs — no PII extracted.
    /// </summary>
    private IEnumerable<InAppNotification> BuildNotifications(
        string eventType,
        string payload,
        Dictionary<string, NotificationTemplate> templateMap,
        int retentionDays,
        DateTimeOffset now)
    {
        var doc = JsonSerializer.Deserialize<JsonElement>(payload);

        switch (eventType)
        {
            case "lead.created":
                {
                    // NTF-R06: Send InApp to listing owner
                    var templateKey = "lead.created.owner";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    var ownerId = GetGuid(doc, "ownerId");
                    if (ownerId == Guid.Empty)
                    {
                        yield break;
                    }

                    var cityId = TryGetGuid(doc, "cityId");
                    yield return InAppNotification.Create(
                        ownerId, cityId, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }

            case "lead.status_changed":
                {
                    // NTF-R06: Send InApp+Push to buyer
                    var templateKey = "lead.status_changed.buyer";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    var buyerId = GetGuid(doc, "buyerId");
                    if (buyerId == Guid.Empty)
                    {
                        yield break;
                    }

                    var cityId = TryGetGuid(doc, "cityId");
                    yield return InAppNotification.Create(
                        buyerId, cityId, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }

            case "listing.approved":
                {
                    // NTF-R06: Send InApp to lister
                    var templateKey = "listing.approved.lister";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    var listerId = GetGuid(doc, "ownerId");
                    if (listerId == Guid.Empty)
                    {
                        yield break;
                    }

                    var cityId = TryGetGuid(doc, "cityId");
                    yield return InAppNotification.Create(
                        listerId, cityId, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }

            case "listing.rejected":
                {
                    // NTF-R06: Send InApp to lister
                    var templateKey = "listing.rejected.lister";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    var listerId = GetGuid(doc, "ownerId");
                    if (listerId == Guid.Empty)
                    {
                        yield break;
                    }

                    var cityId = TryGetGuid(doc, "cityId");
                    yield return InAppNotification.Create(
                        listerId, cityId, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }

            case "kyc.submitted":
                {
                    // NTF-R06: Send InApp to admin (stubbed — adminId from payload or null)
                    var templateKey = "kyc.submitted.admin";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    // Admin notification: use a well-known admin stub ID from payload
                    // In production this would fan out to admin users. Sprint 7 stubs to a single ID.
                    var adminId = TryGetGuid(doc, "adminId");
                    if (!adminId.HasValue)
                    {
                        yield break; // No admin ID in payload — skip gracefully
                    }

                    yield return InAppNotification.Create(
                        adminId.Value, null, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }

            case "kyc.approved":
                {
                    var templateKey = "kyc.approved.user";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    var userId = GetGuid(doc, "userId");
                    if (userId == Guid.Empty)
                    {
                        yield break;
                    }

                    yield return InAppNotification.Create(
                        userId, null, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }

            case "kyc.rejected":
                {
                    var templateKey = "kyc.rejected.user";
                    if (!templateMap.TryGetValue(templateKey, out var tmpl))
                    { LogTemplateMissing(logger, templateKey); yield break; }

                    var userId = GetGuid(doc, "userId");
                    if (userId == Guid.Empty)
                    {
                        yield break;
                    }

                    yield return InAppNotification.Create(
                        userId, null, eventType, templateKey,
                        tmpl.TitleEn, tmpl.BodyEn, retentionDays, now);
                    break;
                }
        }
    }

    private static Guid GetGuid(JsonElement doc, string property)
    {
        return doc.TryGetProperty(property, out var el) && el.GetString() is string s
            ? (Guid.TryParse(s, out var id) ? id : Guid.Empty)
            : Guid.Empty;
    }

    private static Guid? TryGetGuid(JsonElement doc, string property)
    {
        return doc.TryGetProperty(property, out var el) && el.GetString() is string s
            ? (Guid.TryParse(s, out var id) ? id : null)
            : null;
    }
}
