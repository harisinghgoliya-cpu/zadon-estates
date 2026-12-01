using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Domain.Entities;

public class Listing : BaseCityEntity
{
    public string Title { get; private set; } = default!;
    public ListingStatus Status { get; private set; } = ListingStatus.Draft;
    public Guid OwnerId { get; private set; }

    private Listing() { }
}

public enum ListingStatus
{
    Draft,
    InReview,
    Live,
    Paused,
    Expired,
    Sold,
    Archived,
    Removed,
    Rejected,
    Deleted
}
