using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Listings.Application.Commands.RejectListing;

/// <summary>LST-R13, LST-T09. Admin role check enforced by controller.</summary>
internal sealed partial class RejectListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<RejectListingCommandHandler> logger)
    : ICommandHandler<RejectListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing rejected. Module=Listings Operation=RejectListing ListingId={ListingId} AdminId={AdminId}")]
    private static partial void LogRejected(ILogger logger, Guid listingId, Guid adminId);

    public async Task Handle(RejectListingCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct)
            ?? throw new NotFoundException($"Listing {request.ListingId} not found.");

        // Domain method throws LST_INVALID_STATE_TRANSITION if not PendingReview
        listing.Reject(request.Reason, now);

        // AUD-04: admin actions require reason in audit
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_REJECTED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.AdminId,
            CityId: listing.CityId,
            Reason: request.Reason
        ), ct);

        // GEN-ARC-07: Reject → back to Draft, so ensure it's removed from search index if it was ever active.
        // (Reject is from PendingReview, never from Active, so this is a safety stage — worker is idempotent.)
        outboxWriter.Stage("listing.deactivated", new { listingId = listing.Id.ToString() });

        await uow.SaveChangesAsync(ct);

        LogRejected(logger, listing.Id, request.AdminId);
    }
}
