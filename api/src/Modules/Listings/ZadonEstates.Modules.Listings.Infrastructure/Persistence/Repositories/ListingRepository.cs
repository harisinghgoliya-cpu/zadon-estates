using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Infrastructure.Persistence.Repositories;

internal sealed class ListingRepository(ListingsDbContext db) : IListingRepository
{
    public async Task<Listing?> FindByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Listings.IgnoreQueryFilters()   // Need to find soft-deleted too for state checks
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task AddAsync(Listing listing, CancellationToken ct = default)
    {
        await db.Listings.AddAsync(listing, ct);
    }

    public async Task<int> CountActiveByOwnerAsync(Guid ownerId, CancellationToken ct = default)
    {
        return await db.Listings
            .Where(x => x.OwnerId == ownerId && x.Status == ListingStatus.Active)
            .CountAsync(ct);
    }

    public async Task<CursorPage<ListingSummaryDto>> GetByOwnerAsync(
        Guid ownerId, Guid? cursor, int pageSize, CancellationToken ct = default)
    {
        var totalCount = await db.Listings.IgnoreQueryFilters()
            .CountAsync(x => x.OwnerId == ownerId, ct);

        var query = db.Listings.IgnoreQueryFilters()
            .Where(x => x.OwnerId == ownerId)
            .OrderByDescending(x => x.UpdatedAt)
            .ThenBy(x => x.Id);

        if (cursor.HasValue)
        {
            var anchor = await db.Listings.IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == cursor.Value, ct);
            if (anchor is not null)
            {
                query = (IOrderedQueryable<Listing>)query.Where(x =>
                    x.UpdatedAt < anchor.UpdatedAt ||
                    (x.UpdatedAt == anchor.UpdatedAt && x.Id.CompareTo(anchor.Id) > 0));
            }
        }

        var items = await query
            .Take(pageSize + 1)
            .Select(x => new ListingSummaryDto(
                x.Id, x.Title, x.Type, x.Status, x.PriceInPaise,
                x.AreaInSqMetres, x.OriginalAreaUnit, x.OriginalAreaValue,
                x.CityId, x.LocalityId, x.PhotoCount,
                x.CreatedAt, x.UpdatedAt))
            .ToListAsync(ct);

        Guid? nextCursor = null;
        if (items.Count > pageSize)
        {
            items.RemoveAt(items.Count - 1);
            nextCursor = items[^1].Id;
        }

        return new CursorPage<ListingSummaryDto>(items, nextCursor, totalCount);
    }

    public async Task<CursorPage<ListingSummaryDto>> GetPendingReviewAsync(
        Guid? cursor, int pageSize, CancellationToken ct = default)
    {
        var totalCount = await db.Listings
            .CountAsync(x => x.Status == ListingStatus.PendingReview, ct);

        var query = db.Listings
            .Where(x => x.Status == ListingStatus.PendingReview)
            .OrderBy(x => x.SubmittedAt)
            .ThenBy(x => x.Id);

        if (cursor.HasValue)
        {
            var anchor = await db.Listings
                .FirstOrDefaultAsync(x => x.Id == cursor.Value, ct);
            if (anchor is not null)
            {
                query = (IOrderedQueryable<Listing>)query.Where(x =>
                    x.SubmittedAt > anchor.SubmittedAt ||
                    (x.SubmittedAt == anchor.SubmittedAt && x.Id.CompareTo(anchor.Id) > 0));
            }
        }

        var items = await query
            .Take(pageSize + 1)
            .Select(x => new ListingSummaryDto(
                x.Id, x.Title, x.Type, x.Status, x.PriceInPaise,
                x.AreaInSqMetres, x.OriginalAreaUnit, x.OriginalAreaValue,
                x.CityId, x.LocalityId, x.PhotoCount,
                x.CreatedAt, x.UpdatedAt))
            .ToListAsync(ct);

        Guid? nextCursor = null;
        if (items.Count > pageSize)
        {
            items.RemoveAt(items.Count - 1);
            nextCursor = items[^1].Id;
        }

        return new CursorPage<ListingSummaryDto>(items, nextCursor, totalCount);
    }
}
