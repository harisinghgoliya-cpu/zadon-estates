using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Modules.Verification.Application.DTOs;
using ZadonEstates.Modules.Verification.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Verification.Application.Queries.GetMyKycStatus;

/// <summary>VER-R10: never expose PAN or Aadhaar data.</summary>
internal sealed class GetMyKycStatusQueryHandler(IKycRepository kycRepo)
    : IQueryHandler<GetMyKycStatusQuery, KycStatusDto>
{
    public async Task<KycStatusDto> Handle(GetMyKycStatusQuery request, CancellationToken ct)
    {
        var record = await kycRepo.FindByUserIdAsync(request.ActorId, ct);

        if (record is null)
        {
            // No record yet — return Unverified with no details
            return new KycStatusDto(
                Status: KycStatus.Unverified,
                AadhaarLastFour: null,
                HasPan: false,
                HasRera: false,
                ReviewNote: null,
                ReviewedAt: null);
        }

        return new KycStatusDto(
            Status: record.Status,
            AadhaarLastFour: record.AadhaarLastFour,   // last 4 only — VER-R10
            HasPan: record.PanEncrypted is not null,    // boolean only — VER-R10
            HasRera: record.ReraNumber is not null,
            ReviewNote: record.ReviewNote,
            ReviewedAt: record.ReviewedAt);
    }
}
