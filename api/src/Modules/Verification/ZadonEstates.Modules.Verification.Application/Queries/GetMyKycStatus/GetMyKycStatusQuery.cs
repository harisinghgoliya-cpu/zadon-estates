using ZadonEstates.Modules.Verification.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Verification.Application.Queries.GetMyKycStatus;

/// <summary>VER-R10: returns KYC status without exposing PAN or Aadhaar values.</summary>
public sealed record GetMyKycStatusQuery(Guid ActorId) : IQuery<KycStatusDto>;
