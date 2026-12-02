namespace ZadonEstates.Modules.Verification.Application.Abstractions;

// VER-R04, VER-R05: facade used by Listings/Leads modules to check KYC & RERA status
// without crossing into Verification module's internals (GEN-ARC-03).
public interface IVerificationFacade
{
    /// <summary>VER-R05: returns true when the user's KYC status is KycVerified.</summary>
    Task<bool> IsKycVerifiedAsync(Guid userId, CancellationToken ct = default);

    /// <summary>VER-R04: returns true when the user has a RERA number on a verified KYC record.</summary>
    Task<bool> HasValidReraAsync(Guid userId, CancellationToken ct = default);
}
