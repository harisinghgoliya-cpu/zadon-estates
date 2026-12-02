using Microsoft.EntityFrameworkCore;
using Npgsql;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Modules.Admin.Application.Queries.GetDashboardStats;
using ZadonEstates.Modules.Admin.Application.Queries.GetPendingListings;
using ZadonEstates.Modules.Admin.Infrastructure.Persistence;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Infrastructure.Services;

/// <summary>
/// Read-only cross-schema aggregate queries for the Admin module.
/// ADM-R07, ADM-R03. GEN-ARC-03 exception: admin read-only cross-schema SQL only.
/// </summary>
internal sealed class AdminReadStore(AdminDbContext db) : IAdminReadStore
{
    public async Task<DashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        var rows = await db.Database
            .SqlQueryRaw<DashboardStatsRow>(
                @"SELECT
                    (SELECT COUNT(*)::int FROM listings.listings WHERE status = 'PendingReview' AND is_deleted = false) AS pending_listings,
                    0::int AS pending_kyc,
                    (SELECT COUNT(*)::int FROM listings.listings WHERE status = 'Active' AND is_deleted = false) AS active_listings,
                    (SELECT COUNT(*)::int FROM identity.users WHERE is_deleted = false) AS total_users")
            .ToListAsync(ct);

        var row = rows.FirstOrDefault() ?? new DashboardStatsRow(0, 0, 0, 0);
        return new DashboardStatsDto(row.PendingListings, row.PendingKyc, row.ActiveListings, row.TotalUsers);
    }

    public async Task<CursorPage<PendingListingDto>> GetPendingListingsAsync(
        Guid? cursor, int pageSize, CancellationToken ct = default)
    {
        var cursorParam = new NpgsqlParameter("cursor",
            cursor.HasValue ? (object)cursor.Value.ToString() : DBNull.Value);
        var limitParam = new NpgsqlParameter("limit", pageSize + 1);

        var rows = await db.Database
            .SqlQueryRaw<PendingListingRow>(
                @"SELECT id, title, type, price_in_paise, submitted_at
                  FROM listings.listings
                  WHERE status = 'PendingReview'
                    AND is_deleted = false
                    AND (@cursor IS NULL OR id > @cursor::uuid)
                  ORDER BY submitted_at ASC, id ASC
                  LIMIT @limit",
                cursorParam, limitParam)
            .ToListAsync(ct);

        var hasMore = rows.Count > pageSize;
        var items = rows.Take(pageSize)
            .Select(r => new PendingListingDto(
                r.Id, r.Title, r.Type, r.PriceInPaise,
                r.SubmittedAt ?? DateTimeOffset.MinValue))
            .ToList();

        Guid? nextCursor = hasMore ? items[^1].Id : null;
        return new CursorPage<PendingListingDto>(items, nextCursor, items.Count);
    }

    private sealed record DashboardStatsRow(
        int PendingListings,
        int PendingKyc,
        int ActiveListings,
        int TotalUsers);

    private sealed record PendingListingRow(
        Guid Id,
        string Title,
        string Type,
        long PriceInPaise,
        DateTimeOffset? SubmittedAt);
}
