using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.SubmitForReview;

/// <summary>Submit a Draft listing for admin review. LST-T07, LST-R14.</summary>
public sealed record SubmitForReviewCommand(
    Guid ListingId,
    Guid UserId
) : ICommand;
