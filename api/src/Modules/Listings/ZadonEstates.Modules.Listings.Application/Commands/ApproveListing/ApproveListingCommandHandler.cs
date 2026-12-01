using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Commands.ApproveListing;

/// <summary>LST-R12, LST-T08. Admin role check is enforced by the controller's [Authorize] attribute.</summary>
internal sealed partial class ApproveListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<ApproveListingCommandHandler> logger)
    : ICommandHandler<ApproveListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing approved. Module=Listings Operation=ApproveListing ListingId={ListingId} AdminId={AdminId}")]
    private static partial void LogApproved(ILogger logger, Guid listingId, Guid adminId);

    public async Task Handle(ApproveListingCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct)
            ?? throw new NotFoundException($"Listing {request.ListingId} not found.");

        // Domain method throws LST_INVALID_STATE_TRANSITION if not PendingReview (LST-T24)
        listing.Approve(now);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_APPROVED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.AdminId,
            CityId: listing.CityId,
            Reason: null
        ), ct);

        await uow.SaveChangesAsync(ct);

        LogApproved(logger, listing.Id, request.AdminId);
    }
}
