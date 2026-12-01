using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Infrastructure.Persistence.Repositories;

internal sealed class PhotoRepository(ListingsDbContext db) : IPhotoRepository
{
    public async Task<ListingPhoto?> FindByIdAsync(Guid photoId, CancellationToken ct = default)
    {
        return await db.ListingPhotos.FirstOrDefaultAsync(x => x.Id == photoId, ct);
    }

    public async Task AddAsync(ListingPhoto photo, CancellationToken ct = default)
    {
        await db.ListingPhotos.AddAsync(photo, ct);
    }

    public async Task<IReadOnlyList<ListingPhoto>> GetByListingAsync(Guid listingId, CancellationToken ct = default)
    {
        return await db.ListingPhotos
            .Where(x => x.ListingId == listingId)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(ct);
    }
}
