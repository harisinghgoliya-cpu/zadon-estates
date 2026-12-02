using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Verification.Application.Commands.SubmitKyc;

/// <summary>
/// VER-R02, VER-R03, VER-R06: submit KYC documents for review.
/// DigiLockerReference and Pan are raw; handler encrypts before persisting.
/// Never log DigiLockerReference, Pan, or AadhaarLastFour (LOG-04).
/// </summary>
public sealed record SubmitKycCommand(
    Guid ActorId,
    string DigiLockerReference,  // raw — will be encrypted in handler
    string AadhaarLastFour,      // 4 digits only
    string Pan,                  // raw — will be encrypted in handler
    string? ReraNumber,
    Stream? AadhaarDoc,
    string? AadhaarDocFileName,
    Stream? PanDoc,
    string? PanDocFileName
) : ICommand;
