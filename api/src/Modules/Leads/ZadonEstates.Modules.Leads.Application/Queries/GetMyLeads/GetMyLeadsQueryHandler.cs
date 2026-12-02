using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Modules.Leads.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Leads.Application.Queries.GetMyLeads;

internal sealed class GetMyLeadsQueryHandler(
    ILeadRepository leadRepo,
    IListingsReadFacade listingsFacade)
    : IQueryHandler<GetMyLeadsQuery, CursorPage<LeadDto>>
{
    // GEN-API-05: max 50
    private const int MaxPageSize = 50;

    public async Task<CursorPage<LeadDto>> Handle(GetMyLeadsQuery request, CancellationToken ct)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        var (items, nextCursor) = await leadRepo.GetByBuyerAsync(request.BuyerId, request.Cursor, pageSize, ct);

        var dtos = await MapToDtosAsync(items, ct);
        return new CursorPage<LeadDto>(dtos, nextCursor, dtos.Count);
    }

    private async Task<IReadOnlyList<LeadDto>> MapToDtosAsync(IReadOnlyList<Lead> leads, CancellationToken ct)
    {
        var result = new List<LeadDto>(leads.Count);
        foreach (var lead in leads)
        {
            var listing = await listingsFacade.GetListingForLeadAsync(lead.ListingId, ct);
            var title = listing?.Title ?? string.Empty;
            result.Add(ToDto(lead, title));
        }
        return result;
    }

    private static LeadDto ToDto(Lead lead, string listingTitle)
    {
        return new LeadDto(lead.Id, lead.ListingId, listingTitle, lead.BuyerId,
            lead.Status.ToString(), lead.BuyerMessage, lead.SellerNote,
            lead.ExpiresAt, lead.CreatedAt);
    }
}
