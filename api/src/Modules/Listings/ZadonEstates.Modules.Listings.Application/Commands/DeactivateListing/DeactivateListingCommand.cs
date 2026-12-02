using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.DeactivateListing;

/// <summary>Owner deactivates an Active listing → Inactive. LST-T10.</summary>
public sealed record DeactivateListingCommand(
    Guid ListingId,
    Guid UserId
) : ICommand;
