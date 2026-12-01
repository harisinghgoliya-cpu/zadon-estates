using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Leads.Application.Abstractions;

namespace ZadonEstates.Modules.Leads.Infrastructure.Services;

/// <summary>
/// Internal read-only cross-schema facade for listing data.
/// GEN-ARC-05 exception: same DB, read-only query against listings.listings schema.
/// This avoids the full module-to-module coupling; only minimal denormalized fields are read.
/// A proper event-sourced read model is the long-term replacement.
/// </summary>
internal sealed class ListingsReadFacade(IDbContextFactory<ListingsReadDbContext> contextFactory)
    : IListingsReadFacade
{
    public async Task<ListingInfo?> GetListingForLeadAsync(Guid listingId, CancellationToken ct = default)
    {
        await using var ctx = await contextFactory.CreateDbContextAsync(ct);
        return await ctx.Listings
            .Where(x => x.Id == listingId)
            .Select(x => new ListingInfo(x.Id, x.OwnerId, x.AgentId, x.CityId, x.Title, x.Status))
            .FirstOrDefaultAsync(ct);
    }
}
