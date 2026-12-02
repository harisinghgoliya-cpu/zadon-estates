using ZadonEstates.Modules.Admin.Application.Queries.GetDashboardStats;
using ZadonEstates.Modules.Admin.Application.Queries.GetPendingListings;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Abstractions;

/// <summary>
/// Read-only store for cross-schema aggregate queries (dashboard stats, pending listings).
/// GEN-ARC-03 exception: admin dashboard/review-queue may issue read-only cross-schema queries.
/// Implementation lives in Infrastructure and uses raw SQL.
/// </summary>
public interface IAdminReadStore
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default);
    Task<CursorPage<PendingListingDto>> GetPendingListingsAsync(Guid? cursor, int pageSize, CancellationToken ct = default);
}
