using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Domain.Entities;

public sealed class ListingPhoto : BaseEntity
{
    public Guid ListingId { get; private set; }

    // Azure Blob path (not URL — signed URLs generated on request; GEN-SEC-04)
    public string BlobPath { get; private set; } = default!;
    public int SortOrder { get; private set; }
    public bool IsPrimary { get; private set; }

    private ListingPhoto() { }

    public static ListingPhoto Create(Guid listingId, string blobPath, int sortOrder, bool isPrimary, DateTimeOffset now)
    {
        return new ListingPhoto
        {
            ListingId = listingId,
            BlobPath = blobPath,
            SortOrder = sortOrder,
            IsPrimary = isPrimary,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }
}
