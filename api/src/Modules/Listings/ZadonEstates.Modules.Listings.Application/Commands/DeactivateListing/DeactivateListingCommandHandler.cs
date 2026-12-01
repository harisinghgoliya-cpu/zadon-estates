using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Listings.Application.Commands.DeactivateListing;

internal sealed partial class DeactivateListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<DeactivateListingCommandHandler> logger)
    : ICommandHandler<DeactivateListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing deactivated. Module=Listings Operation=DeactivateListing ListingId={ListingId}")]
    private static partial void LogDeactivated(ILogger logger, Guid listingId);

    public async Task Handle(DeactivateListingCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct);

        if (listing is null || listing.OwnerId != request.UserId)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        listing.Deactivate(now);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_DEACTIVATED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.UserId,
            CityId: listing.CityId,
            Reason: null
        ), ct);

        // GEN-ARC-07: stage search de-index event in outbox — committed in same transaction.
        outboxWriter.Stage("listing.deactivated", new { listingId = listing.Id.ToString() });

        await uow.SaveChangesAsync(ct);

        LogDeactivated(logger, listing.Id);
    }
}
