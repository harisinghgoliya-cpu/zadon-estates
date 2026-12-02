using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Commands.UpdateListing;

/// <summary>
/// LST-R10: Draft/PendingReview → full update; Active → minor update only.
/// Returns 404 if not found or not owned by calling user (GEN-API-07).
/// </summary>
internal sealed partial class UpdateListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<UpdateListingCommandHandler> logger)
    : ICommandHandler<UpdateListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing updated. Module=Listings Operation=UpdateListing ListingId={ListingId} UserId={UserId}")]
    private static partial void LogUpdated(ILogger logger, Guid listingId, Guid userId);

    public async Task Handle(UpdateListingCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct);

        // GEN-API-07: return 404 when not found OR not the owner — do not reveal existence to other users
        if (listing is null || listing.OwnerId != request.UserId)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        if (listing.Status == ListingStatus.Active)
        {
            // LST-R10: Active listing — only minor fields
            listing.UpdateMinorFields(request.Description, request.PriceInPaise, now);
        }
        else
        {
            // Draft / PendingReview — full update
            listing.UpdateAllFields(
                request.Title, request.Description, request.PriceInPaise,
                request.AreaInSqMetres, request.OriginalAreaValue, request.OriginalAreaUnit,
                request.AddressLine, now);
        }

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_UPDATED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.UserId,
            CityId: listing.CityId,
            Reason: null
        ), ct);

        await uow.SaveChangesAsync(ct);

        LogUpdated(logger, listing.Id, request.UserId);
    }
}
