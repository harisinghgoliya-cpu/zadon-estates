using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Listings.Application.Commands.ReactivateListing;

internal sealed partial class ReactivateListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<ReactivateListingCommandHandler> logger)
    : ICommandHandler<ReactivateListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing reactivated. Module=Listings Operation=ReactivateListing ListingId={ListingId}")]
    private static partial void LogReactivated(ILogger logger, Guid listingId);

    public async Task Handle(ReactivateListingCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct);

        if (listing is null || listing.OwnerId != request.UserId)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        listing.Reactivate(now);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_REACTIVATED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.UserId,
            CityId: listing.CityId,
            Reason: null
        ), ct);

        // GEN-ARC-07: Reactivate → Active, re-index in search (SRC-R06).
        outboxWriter.Stage("listing.activated", new
        {
            id = listing.Id.ToString(),
            title = listing.Title,
            description = listing.Description,
            type = listing.Type.ToString(),
            priceInPaise = listing.PriceInPaise,
            areaInSqMetres = listing.AreaInSqMetres,
            originalAreaUnit = listing.OriginalAreaUnit.ToString(),
            originalAreaValue = listing.OriginalAreaValue,
            cityId = listing.CityId.ToString(),
            localityId = listing.LocalityId.ToString(),
            localityName = listing.LocalityId.ToString(), // TODO Sprint 4: resolve from master data facade
            status = "Active",
            approvedAt = listing.ApprovedAt ?? now,
            latitude = listing.Latitude,
            longitude = listing.Longitude,
        });

        await uow.SaveChangesAsync(ct);

        LogReactivated(logger, listing.Id);
    }
}
