using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.ApproveListing;

/// <summary>Admin approves a PendingReview listing → Active. LST-R12, LST-T08.</summary>
public sealed record ApproveListingCommand(
    Guid ListingId,
    Guid AdminId
) : ICommand;
