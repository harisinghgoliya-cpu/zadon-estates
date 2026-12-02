using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetDashboardStats;

/// <summary>Admin dashboard counters. ADM-R07.</summary>
public sealed record GetDashboardStatsQuery : IQuery<DashboardStatsDto>;

public sealed record DashboardStatsDto(
    int PendingListings,
    int PendingKyc,
    int ActiveListings,
    int TotalUsers);
