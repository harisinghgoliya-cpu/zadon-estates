namespace ZadonEstates.Modules.Notifications.Application.DTOs;

/// <summary>Wire DTO — no PII (NTF-R08, LOG-04).</summary>
public sealed record NotificationDto(
    Guid Id,
    string EventType,
    string Title,
    string Body,
    bool IsRead,
    DateTimeOffset? ReadAt,
    DateTimeOffset CreatedAt);
