using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Verification.Application.Commands.RejectKyc;

/// <summary>VER-R06, VER-R09, AUD-05: admin rejects KYC with mandatory reason.</summary>
public sealed record RejectKycCommand(
    Guid AdminId,
    Guid RecordId,
    string Reason      // AUD-05: mandatory reason for admin action
) : ICommand;
