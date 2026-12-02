namespace ZadonEstates.Modules.Notifications.Infrastructure.Configuration;

/// <summary>
/// Bound from appsettings "Notifications" section.
/// Required keys (documented here per sprint instructions):
///   "Notifications:RetentionDays" (int, default 90) — NTF-R05: notifications expire after this many days.
///   "ConnectionStrings:DefaultConnection" — Postgres connection string for NotificationsDbContext.
/// </summary>
public sealed class NotificationsOptions
{
    public const string SectionName = "Notifications";

    /// <summary>NTF-R05: in-app notifications expire after this many days. Default: 90.</summary>
    public int RetentionDays { get; init; } = 90;
}
