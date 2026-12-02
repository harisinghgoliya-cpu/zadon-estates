using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Modules.Leads.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Leads.Application.Queries.GetListingLeads;

internal sealed class GetListingLeadsQueryHandler(
    ILeadRepository leadRepo,
    IListingsReadFacade listingsFacade)
    : IQueryHandler<GetListingLeadsQuery, CursorPage<LeadDto>>
{
    // GEN-API-05: max 50
    private const int MaxPageSize = 50;

    public async Task<CursorPage<LeadDto>> Handle(GetListingLeadsQuery request, CancellationToken ct)
    {
        // LDS-R05: actor must be owner or agent — verify via listing info
        var listing = await listingsFacade.GetListingForLeadAsync(request.ListingId, ct)
            ?? throw new NotFoundException($"Listing {request.ListingId} not found.");

        if (request.ActorId != listing.OwnerId && request.ActorId != listing.AgentId)
        {
            throw new ForbiddenException("Only the listing owner or assigned agent can view leads for this listing.");
        }

        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        var (items, nextCursor) = await leadRepo.GetByListingAsync(request.ListingId, request.Cursor, pageSize, ct);

        var dtos = items.Select(lead => ToDto(lead, listing.Title)).ToList();
        return new CursorPage<LeadDto>(dtos, nextCursor, dtos.Count);
    }

    private static LeadDto ToDto(Lead lead, string listingTitle)
    {
        return new LeadDto(lead.Id, lead.ListingId, listingTitle, lead.BuyerId,
            lead.Status.ToString(), lead.BuyerMessage, lead.SellerNote,
            lead.ExpiresAt, lead.CreatedAt);
    }
}
