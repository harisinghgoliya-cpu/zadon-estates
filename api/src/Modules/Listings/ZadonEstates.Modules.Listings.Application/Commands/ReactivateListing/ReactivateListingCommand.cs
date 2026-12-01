using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.ReactivateListing;

/// <summary>Owner reactivates an Inactive listing → Active. LST-T11.</summary>
public sealed record ReactivateListingCommand(
    Guid ListingId,
    Guid UserId
) : ICommand;
