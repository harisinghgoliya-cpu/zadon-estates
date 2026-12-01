using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetPendingListings;

/// <summary>
/// ADM-R03: Admin views pending listings queue.
/// Cross-schema raw SQL is delegated to IAdminReadStore (implemented in Infrastructure).
/// GEN-API-05: cursor-based pagination, max 50.
/// </summary>
internal sealed class GetPendingListingsQueryHandler(IAdminReadStore readStore)
    : IQueryHandler<GetPendingListingsQuery, CursorPage<PendingListingDto>>
{
    public Task<CursorPage<PendingListingDto>> Handle(GetPendingListingsQuery request, CancellationToken cancellationToken)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        return readStore.GetPendingListingsAsync(request.Cursor, pageSize, cancellationToken);
    }
}
