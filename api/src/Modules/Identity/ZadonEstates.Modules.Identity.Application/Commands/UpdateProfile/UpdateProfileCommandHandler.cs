using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Identity.Application.Commands.UpdateProfile;

// IDN-R05: profile update with optimistic concurrency (IDN-T23) and audit (AUD-01)
internal sealed class UpdateProfileCommandHandler(
    IUserRepository userRepo,
    IIdentityUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time)
    : ICommandHandler<UpdateProfileCommand>
{
    public async Task Handle(UpdateProfileCommand request, CancellationToken ct)
    {
        var user = await userRepo.FindByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        // Capture before values for audit diff
        var oldName = user.Name;
        var oldLang = user.PreferredLanguage;
        var oldCity = user.HomeCityId;

        user.UpdateProfile(request.Name, request.PreferredLanguage, request.HomeCityId, time.GetUtcNow());

        // IDN-T23: optimistic concurrency — apply the caller's row version as the expected value
        userRepo.SetRowVersion(user, request.RowVersion);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "PROFILE_UPDATED",
            Module: "Identity",
            EntityId: user.Id,
            EntityType: "User",
            ActorId: user.Id,
            CityId: request.HomeCityId,
            Reason: null,
            ChangedFields: BuildChangedFields(oldName, request.Name, oldLang, request.PreferredLanguage, oldCity, request.HomeCityId)
        ), ct);

        await uow.BeginAsync(ct);
        try
        {
            // SaveChangesAsync translates DbUpdateConcurrencyException → ConflictException (IDN-T23)
            await uow.SaveChangesAsync(ct);
            await uow.CommitAsync(ct);
        }
        catch
        {
            await uow.RollbackAsync(ct);
            throw;
        }
    }

    private static Dictionary<string, ChangedField>? BuildChangedFields(
        string oldName, string newName, string oldLang, string newLang, Guid oldCity, Guid newCity)
    {
        var fields = new Dictionary<string, ChangedField>();
        if (oldName != newName) { fields["name"] = new(oldName, newName); }
        if (oldLang != newLang) { fields["preferredLanguage"] = new(oldLang, newLang); }
        if (oldCity != newCity) { fields["homeCityId"] = new(oldCity.ToString(), newCity.ToString()); }
        return fields.Count > 0 ? fields : null;
    }
}
