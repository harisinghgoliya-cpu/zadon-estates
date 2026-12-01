using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Commands.SubmitForReview;

/// <summary>LST-T05, LST-T06, LST-T07, LST-R14. Domain throws LST_INSUFFICIENT_PHOTOS if fewer than 3 photos.</summary>
internal sealed partial class SubmitForReviewCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<SubmitForReviewCommandHandler> logger)
    : ICommandHandler<SubmitForReviewCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing submitted for review. Module=Listings Operation=SubmitForReview ListingId={ListingId}")]
    private static partial void LogSubmitted(ILogger logger, Guid listingId);

    public async Task Handle(SubmitForReviewCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct);

        if (listing is null || listing.OwnerId != request.UserId)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        // Domain method handles: state check + photo count check (LST-T05/T06/T07)
        listing.SubmitForReview(now);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_SUBMITTED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.UserId,
            CityId: listing.CityId,
            Reason: null
        ), ct);

        await uow.SaveChangesAsync(ct);

        LogSubmitted(logger, listing.Id);
    }
}
