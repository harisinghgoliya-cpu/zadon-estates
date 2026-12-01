using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Modules.Leads.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Leads.Application.Commands.CreateLead;

/// <summary>
/// LDS-R01: Any authenticated user can create a lead on an Active listing.
/// LDS-R02: User cannot create a lead on their own listing.
/// LDS-R03: Max 1 active lead per buyer per listing — returns existing if found.
/// LDS-R06: Expiry days from configuration (never hardcoded).
/// LDS-R07: Audited via IAuditWriter in same transaction.
/// </summary>
internal sealed partial class CreateLeadCommandHandler(
    ILeadRepository leadRepo,
    IListingsReadFacade listingsFacade,
    ILeadsUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    IConfiguration config,
    TimeProvider time,
    ILogger<CreateLeadCommandHandler> logger)
    : ICommandHandler<CreateLeadCommand, LeadDto>
{
    // GEN-ARC-08: never hardcode — read from configuration (LDS-R06)
    private const int DefaultExpiryDays = 30;

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Lead created. Module=Leads Operation=CreateLead LeadId={LeadId} BuyerId={BuyerId} ListingId={ListingId}")]
    private static partial void LogCreated(ILogger logger, Guid leadId, Guid buyerId, Guid listingId);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Duplicate lead returned. Module=Leads Operation=CreateLead ExistingLeadId={LeadId} BuyerId={BuyerId} ListingId={ListingId}")]
    private static partial void LogDuplicate(ILogger logger, Guid leadId, Guid buyerId, Guid listingId);

    public async Task<LeadDto> Handle(CreateLeadCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        // Load listing info via read-only cross-schema facade (GEN-ARC-05 exception: same DB, read-only)
        var listing = await listingsFacade.GetListingForLeadAsync(request.ListingId, ct)
            ?? throw new NotFoundException($"Listing {request.ListingId} not found or not active.");

        // LDS-R01: listing must be Active
        if (listing.Status != "Active")
        {
            throw new NotFoundException($"Listing {request.ListingId} not found or not active.");
        }

        // LDS-R02: buyer cannot lead on their own listing
        if (request.ActorId == listing.OwnerId)
        {
            throw new DomainValidationException("LDS_SELF_LEAD_NOT_ALLOWED",
                "You cannot create a lead on your own listing.");
        }

        // LDS-R03: max 1 active lead per buyer per listing — return existing if found
        var existing = await leadRepo.FindActiveBuyerLeadAsync(request.ActorId, request.ListingId, ct);
        if (existing is not null)
        {
            LogDuplicate(logger, existing.Id, request.ActorId, request.ListingId);
            return MapToDto(existing, listing.Title);
        }

        // LDS-R06: read expiry days from config — never hardcode
        var expiryDays = config.GetValue<int?>("Leads:ExpiryDays") ?? DefaultExpiryDays;

        var lead = Lead.Create(
            listingId: request.ListingId,
            buyerId: request.ActorId,
            ownerId: listing.OwnerId,
            agentId: listing.AgentId,
            cityId: listing.CityId,
            message: request.Message,
            now: now,
            expiryDays: expiryDays);

        await leadRepo.AddAsync(lead, ct);

        // LDS-R07: audit in same transaction (AUD-06)
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LEAD_CREATED",
            Module: "Leads",
            EntityId: lead.Id,
            EntityType: "Lead",
            ActorId: request.ActorId,
            CityId: lead.CityId,
            Reason: null
        ), ct);

        // GEN-ARC-07: stage outbox event for future Notifications module
        outboxWriter.Stage("lead.created", new
        {
            id = lead.Id.ToString(),
            listingId = lead.ListingId.ToString(),
            buyerId = lead.BuyerId.ToString(),
            ownerId = lead.OwnerId.ToString(),
            agentId = lead.AgentId?.ToString(),
            cityId = lead.CityId.ToString(),
            createdAt = now,
        });

        await uow.SaveChangesAsync(ct);

        LogCreated(logger, lead.Id, request.ActorId, request.ListingId);

        return MapToDto(lead, listing.Title);
    }

    private static LeadDto MapToDto(Lead lead, string listingTitle)
    {
        return new LeadDto(
            lead.Id,
            lead.ListingId,
            listingTitle,
            lead.BuyerId,
            lead.Status.ToString(),
            lead.BuyerMessage,
            lead.SellerNote,
            lead.ExpiresAt,
            lead.CreatedAt);
    }
}
