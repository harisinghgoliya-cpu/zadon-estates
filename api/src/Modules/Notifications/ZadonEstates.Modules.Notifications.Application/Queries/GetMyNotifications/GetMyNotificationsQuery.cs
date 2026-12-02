using ZadonEstates.Modules.Notifications.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Queries.GetMyNotifications;

/// <summary>NTF-R04: cursor-paged list of in-app notifications. GEN-API-05: default 20.</summary>
public sealed record GetMyNotificationsQuery(Guid UserId, Guid? Cursor, int PageSize = 20)
    : IQuery<CursorPage<NotificationDto>>;
