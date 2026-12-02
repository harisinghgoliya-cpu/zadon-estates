using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Identity.Application.Commands.SuspendUser;

// IDN-R13: Admin can suspend a user, reason required (AUD-05)
public sealed record SuspendUserCommand(Guid UserId, string Reason) : ICommand;
