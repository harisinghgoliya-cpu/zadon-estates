using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Queries.GetUnreadCount;

/// <summary>
/// Returns the unread notification count for a user.
/// NTF-R07: implementation layer uses Redis cache; falls back to DB on cache miss.
/// </summary>
public sealed record GetUnreadCountQuery(Guid UserId) : IQuery<int>;
