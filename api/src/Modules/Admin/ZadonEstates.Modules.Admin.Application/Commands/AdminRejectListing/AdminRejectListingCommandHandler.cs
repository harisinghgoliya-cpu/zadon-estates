using MediatR;
using Microsoft.Extensions.Logging;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Commands.AdminRejectListing;

/// <summary>ADM-R03: Admin rejects listing — delegates to Listings module via MediatR.</summary>
internal sealed partial class AdminRejectListingCommandHandler(
    IMediator mediator,
    ILogger<AdminRejectListingCommandHandler> logger)
    : ICommandHandler<AdminRejectListingCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Admin rejected listing. Module=Admin Operation=AdminRejectListing ListingId={ListingId} AdminId={AdminId}")]
    private static partial void LogRejected(ILogger logger, Guid listingId, Guid adminId);

    public async Task Handle(AdminRejectListingCommand request, CancellationToken cancellationToken)
    {
        await mediator.Send(
            new Listings.Application.Commands.RejectListing.RejectListingCommand(
                request.ListingId, request.AdminId, request.Reason),
            cancellationToken);

        LogRejected(logger, request.ListingId, request.AdminId);
    }
}
