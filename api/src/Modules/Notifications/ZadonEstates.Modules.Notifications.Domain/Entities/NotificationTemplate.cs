namespace ZadonEstates.Modules.Notifications.Domain.Entities;

/// <summary>
/// Template stored in DB — NTF-R03: NEVER hardcode message text.
/// </summary>
public sealed class NotificationTemplate
{
    /// <summary>"lead.created.owner"</summary>
    public string Key { get; init; } = default!;

    public string TitleEn { get; init; } = default!;
    public string TitleHi { get; init; } = default!;
    public string BodyEn { get; init; } = default!;
    public string BodyHi { get; init; } = default!;

    /// <summary>e.g. "lead.created"</summary>
    public string EventType { get; init; } = default!;

    /// <summary>"owner" | "buyer" | "lister" | "user" | "admin"</summary>
    public string Recipient { get; init; } = default!;
}
