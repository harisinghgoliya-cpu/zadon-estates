using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetDashboardStats;

/// <summary>
/// ADM-R07: Dashboard stats — pending listing count, pending KYC count, active listings, total users.
/// Cross-schema raw SQL is delegated to IAdminReadStore (implemented in Infrastructure).
/// </summary>
internal sealed class GetDashboardStatsQueryHandler(IAdminReadStore readStore)
    : IQueryHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        return await readStore.GetDashboardStatsAsync(cancellationToken);
    }
}
