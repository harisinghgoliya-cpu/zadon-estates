namespace ZadonEstates.Modules.Identity.Application.Abstractions;

public interface IIdentityFacade
{
    Task<Guid?> GetUserIdByPhoneAsync(string phone, CancellationToken ct = default);
    Task<bool> IsUserActiveAsync(Guid userId, CancellationToken ct = default);
}
