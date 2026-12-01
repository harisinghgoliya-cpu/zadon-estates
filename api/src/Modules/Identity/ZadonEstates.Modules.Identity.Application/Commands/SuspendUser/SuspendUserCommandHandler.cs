using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Identity.Application.Commands.SuspendUser;

// IDN-R13: Admin suspend — sets status to Suspended, writes audit event, requires reason (AUD-05)
internal sealed class SuspendUserCommandHandler(
    IUserRepository userRepo,
    IIdentityUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time)
    : ICommandHandler<SuspendUserCommand>
{
    public async Task Handle(SuspendUserCommand request, CancellationToken ct)
    {
        var user = await userRepo.FindByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("COMMON_NOT_FOUND");

        var previousStatus = user.Status.ToString();

        user.Suspend(time.GetUtcNow());

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "identity.user_suspended",
            Module: "Identity",
            EntityId: user.Id,
            EntityType: "User",
            ActorId: null,  // populated by admin context at the endpoint layer
            CityId: user.HomeCityId,
            Reason: request.Reason,
            ChangedFields: new Dictionary<string, ChangedField>
            {
                ["status"] = new ChangedField(previousStatus, user.Status.ToString()),
            }
        ), ct);

        await uow.BeginAsync(ct);
        try
        {
            await uow.SaveChangesAsync(ct);
            await uow.CommitAsync(ct);
        }
        catch
        {
            await uow.RollbackAsync(ct);
            throw;
        }
    }
}
