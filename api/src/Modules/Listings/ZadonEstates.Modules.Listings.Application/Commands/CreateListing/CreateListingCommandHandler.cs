using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.CreateListing;

// LST-R09: active listing limits from config — not hard-coded (GEN-ARC-08)
internal sealed partial class CreateListingCommandHandler(
    IListingRepository listingRepo,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    IConfiguration config,
    TimeProvider time,
    ILogger<CreateListingCommandHandler> logger)
    : ICommandHandler<CreateListingCommand, Guid>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Listing created. Module=Listings Operation=CreateListing Outcome=Draft ListingId={ListingId} OwnerId={OwnerId}")]
    private static partial void LogListingCreated(ILogger logger, Guid listingId, Guid ownerId);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Active listing limit reached. Module=Listings Operation=CreateListing Outcome=LimitReached OwnerId={OwnerId}")]
    private static partial void LogLimitReached(ILogger logger, Guid ownerId);

    public async Task<Guid> Handle(CreateListingCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        // LST-R09: check active listing limit from config (GEN-ARC-08: no hard-coded limits)
        var activeCount = await listingRepo.CountActiveByOwnerAsync(request.OwnerId, ct);
        // Default Owner limit = 5; Agent = 50; Builder = 100 — role-specific limits applied by caller
        var maxActive = config.GetValue<int>("Listings:MaxActiveListings:Default", 5);

        if (activeCount >= maxActive)
        {
            LogLimitReached(logger, request.OwnerId);
            throw new DomainValidationException("LST_ACTIVE_LIMIT_REACHED",
                $"You have reached the maximum active listing limit ({maxActive}).");
        }

        var listing = Listing.Create(
            ownerId: request.OwnerId,
            cityId: request.CityId,
            localityId: request.LocalityId,
            landmarkId: request.LandmarkId,
            type: request.Type,
            title: request.Title,
            description: request.Description,
            priceInPaise: request.PriceInPaise,
            areaSqM: request.AreaInSqMetres,
            origAreaValue: request.OriginalAreaValue,
            origUnit: request.OriginalAreaUnit,
            addressLine: request.AddressLine,
            reraNumber: request.ReraNumber,
            now: now);

        await listingRepo.AddAsync(listing, ct);

        // AUD-01: write audit event in same transaction
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LISTING_CREATED",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.OwnerId,
            CityId: request.CityId,
            Reason: null
        ), ct);

        await uow.SaveChangesAsync(ct);

        LogListingCreated(logger, listing.Id, request.OwnerId);

        return listing.Id;
    }
}
