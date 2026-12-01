using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Commands.AdminApproveListing;

/// <summary>
/// Admin approves a listing. ADM-R01, ADM-R02, ADM-R03.
/// Handler delegates to ApproveListingCommand in Listings module via MediatR.
/// Reason is mandatory for all admin actions (ADM-R02, AUD-05).
/// </summary>
public sealed record AdminApproveListingCommand(Guid ListingId, Guid AdminId, string Reason) : ICommand;
