using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.RejectListing;

/// <summary>Admin rejects a PendingReview listing → Draft. LST-R13, LST-T09.</summary>
public sealed record RejectListingCommand(
    Guid ListingId,
    Guid AdminId,
    string Reason    // Required for admin actions (AUD-01, AUD-04)
) : ICommand;
