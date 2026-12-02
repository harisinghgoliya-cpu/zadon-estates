using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Verification.Application.Commands.ApproveKyc;

/// <summary>VER-R09, AUD-05: admin approves KYC with mandatory note.</summary>
public sealed record ApproveKycCommand(
    Guid AdminId,
    Guid RecordId,
    string Note        // AUD-05: mandatory reason for admin action
) : ICommand;
