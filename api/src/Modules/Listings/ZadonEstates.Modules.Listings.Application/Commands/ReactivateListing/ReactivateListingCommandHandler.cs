using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Commands.ReactivateListing;

internal sealed partial class ReactivateListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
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

        await uow.SaveChangesAsync(ct);

        LogReactivated(logger, listing.Id);
    }
}
