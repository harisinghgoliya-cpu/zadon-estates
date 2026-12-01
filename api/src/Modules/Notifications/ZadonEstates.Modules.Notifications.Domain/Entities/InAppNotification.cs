using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Domain.Entities;

/// <summary>
/// An in-app notification for a user.
/// NTF-R01: created by background worker, never directly in a request handler.
/// NTF-R04: InApp channel cannot be opted out.
/// NTF-R05: expires after RetentionDays from config.
/// NTF-R08: title/body rendered from templates — no PII in payload.
/// </summary>
public sealed class InAppNotification : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid? CityId { get; private set; }

    /// <summary>e.g. "lead.created"</summary>
    public string EventType { get; private set; } = default!;

    /// <summary>e.g. "lead.created.owner"</summary>
    public string TemplateKey { get; private set; } = default!;

    /// <summary>Rendered title from template (NTF-R03). No PII (NTF-R08).</summary>
    public string Title { get; private set; } = default!;

    /// <summary>Rendered body from template (NTF-R03). No PII (NTF-R08).</summary>
    public string Body { get; private set; } = default!;

    public bool IsRead { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }

    /// <summary>NTF-R05: set from Notifications:RetentionDays config.</summary>
    public DateTimeOffset ExpiresAt { get; private set; }

    private InAppNotification() { }

    /// <summary>Factory — NTF-R05: ExpiresAt = now + retentionDays.</summary>
    public static InAppNotification Create(
        Guid userId,
        Guid? cityId,
        string eventType,
        string templateKey,
        string title,
        string body,
        int retentionDays,
        DateTimeOffset now)
    {
        return new InAppNotification
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            CityId = cityId,
            EventType = eventType,
            TemplateKey = templateKey,
            Title = title,
            Body = body,
            IsRead = false,
            ExpiresAt = now.AddDays(retentionDays),
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    /// <summary>Mark as read — idempotent (NTF-R07: invalidate Redis cache on caller side).</summary>
    public void MarkRead(DateTimeOffset now)
    {
        if (IsRead)
        {
            return;
        }

        IsRead = true;
        ReadAt = now;
        UpdatedAt = now;
    }
}
