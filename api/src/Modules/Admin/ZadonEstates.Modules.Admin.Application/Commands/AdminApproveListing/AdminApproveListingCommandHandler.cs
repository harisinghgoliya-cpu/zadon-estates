using MediatR;
using Microsoft.Extensions.Logging;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Commands.AdminApproveListing;

/// <summary>
/// ADM-R03: Admin approves listing — delegates to Listings module via MediatR.
/// The Admin module must NOT reference Listings.Infrastructure directly (GEN-ARC-03).
/// MediatR dispatch crosses the module boundary safely via the in-process bus.
/// </summary>
internal sealed partial class AdminApproveListingCommandHandler(
    IMediator mediator,
    ILogger<AdminApproveListingCommandHandler> logger)
    : ICommandHandler<AdminApproveListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Admin approved listing. Module=Admin Operation=AdminApproveListing ListingId={ListingId} AdminId={AdminId}")]
    private static partial void LogApproved(ILogger logger, Guid listingId, Guid adminId);

    public async Task Handle(AdminApproveListingCommand request, CancellationToken cancellationToken)
    {
        // Delegate to the Listings module's own command — Admin acts as the authorised actor.
        // The ApproveListingCommand lives in Listings.Application (a safe cross-module reference).
        await mediator.Send(
            new Listings.Application.Commands.ApproveListing.ApproveListingCommand(
                request.ListingId, request.AdminId),
            cancellationToken);

        LogApproved(logger, request.ListingId, request.AdminId);
    }
}
