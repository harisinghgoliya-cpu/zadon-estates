using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Verification.Application.Queries.GetKycDocumentUrl;

/// <summary>VER-R07, VER-R08: returns a 5-min signed URL and writes an audit event.</summary>
/// <param name="ActorId">The requesting user (or admin).</param>
/// <param name="RecordId">KycRecord ID.</param>
/// <param name="DocType">"aadhaar" or "pan".</param>
public sealed record GetKycDocumentUrlQuery(Guid ActorId, Guid RecordId, string DocType) : IQuery<Uri>;
