using ZadonEstates.Modules.Listings.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Application.Abstractions;

public interface IPhotoRepository
{
    Task<ListingPhoto?> FindByIdAsync(Guid photoId, CancellationToken ct = default);
    Task AddAsync(ListingPhoto photo, CancellationToken ct = default);
    Task<IReadOnlyList<ListingPhoto>> GetByListingAsync(Guid listingId, CancellationToken ct = default);
}
