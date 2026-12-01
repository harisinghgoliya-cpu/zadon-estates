using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Commands.AdminRejectListing;

/// <summary>
/// Admin rejects a listing. ADM-R01, ADM-R02, ADM-R03.
/// Handler delegates to RejectListingCommand in Listings module via MediatR.
/// </summary>
public sealed record AdminRejectListingCommand(Guid ListingId, Guid AdminId, string Reason) : ICommand;
