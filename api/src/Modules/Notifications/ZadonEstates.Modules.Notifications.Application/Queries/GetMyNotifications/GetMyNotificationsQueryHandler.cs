using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Modules.Notifications.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Queries.GetMyNotifications;

internal sealed class GetMyNotificationsQueryHandler(INotificationsRepository repo)
    : IQueryHandler<GetMyNotificationsQuery, CursorPage<NotificationDto>>
{
    private const int MaxPageSize = 50; // GEN-API-05

    public async Task<CursorPage<NotificationDto>> Handle(
        GetMyNotificationsQuery request, CancellationToken ct)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        var (items, nextCursor) = await repo.GetAsync(request.UserId, request.Cursor, pageSize, ct);
        var dtos = items.Select(n => new NotificationDto(
            n.Id, n.EventType, n.Title, n.Body, n.IsRead, n.ReadAt, n.CreatedAt))
            .ToList();
        return new CursorPage<NotificationDto>(dtos, nextCursor, dtos.Count);
    }
}
