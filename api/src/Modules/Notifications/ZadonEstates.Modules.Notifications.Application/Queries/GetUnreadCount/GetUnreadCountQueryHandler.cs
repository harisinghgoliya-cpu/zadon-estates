using ZadonEstates.Modules.Notifications.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Queries.GetUnreadCount;

internal sealed class GetUnreadCountQueryHandler(INotificationsRepository repo)
    : IQueryHandler<GetUnreadCountQuery, int>
{
    public async Task<int> Handle(GetUnreadCountQuery request, CancellationToken ct)
    {
        return await repo.GetUnreadCountAsync(request.UserId, ct);
    }
}
