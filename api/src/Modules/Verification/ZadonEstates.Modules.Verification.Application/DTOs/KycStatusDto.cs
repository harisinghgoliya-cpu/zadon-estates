using ZadonEstates.Modules.Verification.Domain.Entities;

namespace ZadonEstates.Modules.Verification.Application.DTOs;

// VER-R10: never expose PAN or Aadhaar number; show only last-four and boolean flags
public sealed record KycStatusDto(
    KycStatus Status,
    string? AadhaarLastFour,   // show only last 4 digits — VER-R10
    bool HasPan,               // boolean only, never expose PAN value — VER-R10
    bool HasRera,
    string? ReviewNote,
    DateTimeOffset? ReviewedAt);
