using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Modules.Leads.Domain.Entities;

namespace ZadonEstates.Modules.Leads.Infrastructure.Persistence.Repositories;

internal sealed class LeadRepository(LeadsDbContext db) : ILeadRepository
{
    public async Task<Lead?> FindByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Leads
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// LDS-R03: Returns an active (non-expired, non-closed) lead for a buyer+listing pair.
    /// </summary>
    public async Task<Lead?> FindActiveBuyerLeadAsync(Guid buyerId, Guid listingId, CancellationToken ct = default)
    {
        return await db.Leads
            .Where(x => x.BuyerId == buyerId
                        && x.ListingId == listingId
                        && x.Status != LeadStatus.Expired
                        && x.Status != LeadStatus.Closed)
            .FirstOrDefaultAsync(ct);
    }

    public async Task AddAsync(Lead lead, CancellationToken ct = default)
    {
        await db.Leads.AddAsync(lead, ct);
    }

    /// <summary>
    /// LDS-R09: Cursor-based pagination ordered by CreatedAt desc + Id.
    /// </summary>
    public async Task<(IReadOnlyList<Lead> Items, Guid? NextCursor)> GetByBuyerAsync(
        Guid buyerId, Guid? cursor, int pageSize, CancellationToken ct = default)
    {
        var query = db.Leads
            .Where(x => x.BuyerId == buyerId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id);

        query = await ApplyCursorAsync(query, cursor, ct);

        var items = await query.Take(pageSize + 1).ToListAsync(ct);
        return ExtractPage(items, pageSize);
    }

    /// <summary>
    /// LDS-R09: Cursor-based pagination for seller/agent view.
    /// </summary>
    public async Task<(IReadOnlyList<Lead> Items, Guid? NextCursor)> GetByListingAsync(
        Guid listingId, Guid? cursor, int pageSize, CancellationToken ct = default)
    {
        var query = db.Leads
            .Where(x => x.ListingId == listingId)
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id);

        query = await ApplyCursorAsync(query, cursor, ct);

        var items = await query.Take(pageSize + 1).ToListAsync(ct);
        return ExtractPage(items, pageSize);
    }

    private async Task<IOrderedQueryable<Lead>> ApplyCursorAsync(
        IOrderedQueryable<Lead> query, Guid? cursor, CancellationToken ct)
    {
        if (cursor.HasValue)
        {
            var anchor = await db.Leads
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == cursor.Value, ct);
            if (anchor is not null)
            {
                query = (IOrderedQueryable<Lead>)query.Where(x =>
                    x.CreatedAt < anchor.CreatedAt ||
                    (x.CreatedAt == anchor.CreatedAt && x.Id.CompareTo(anchor.Id) > 0));
            }
        }
        return query;
    }

    private static (IReadOnlyList<Lead> Items, Guid? NextCursor) ExtractPage(List<Lead> items, int pageSize)
    {
        Guid? nextCursor = null;
        if (items.Count > pageSize)
        {
            items.RemoveAt(items.Count - 1);
            nextCursor = items[^1].Id;
        }
        return (items, nextCursor);
    }
}
