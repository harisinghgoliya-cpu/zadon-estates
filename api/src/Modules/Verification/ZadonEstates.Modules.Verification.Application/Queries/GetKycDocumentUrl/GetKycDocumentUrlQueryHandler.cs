using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Verification.Application.Queries.GetKycDocumentUrl;

/// <summary>
/// VER-R07: returns a 5-min signed URL.
/// VER-R08: every document view is audited.
/// LOG-04: never log the returned URL.
/// </summary>
internal sealed class GetKycDocumentUrlQueryHandler(
    IKycRepository kycRepo,
    IDocumentStorageService storage,
    IAuditWriter auditWriter,
    IVerificationUnitOfWork uow)
    : IQueryHandler<GetKycDocumentUrlQuery, Uri>
{
    public async Task<Uri> Handle(GetKycDocumentUrlQuery request, CancellationToken ct)
    {
        var record = await kycRepo.FindByIdAsync(request.RecordId, ct)
            ?? throw new NotFoundException($"KycRecord {request.RecordId} not found.");

        // Ownership check: requester must own the record (GEN-API: return 404 not 403 for other's private resources)
        if (record.UserId != request.ActorId)
        {
            throw new NotFoundException($"KycRecord {request.RecordId} not found.");
        }

        var blobKey = request.DocType.ToLowerInvariant() switch
        {
            "aadhaar" => record.AadhaarDocKey,
            "pan" => record.PanDocKey,
            _ => throw new ArgumentException($"Unknown DocType '{request.DocType}'. Use 'aadhaar' or 'pan'.")
        };

        // VER-R07: 5-min signed URL
        var signedUrl = await storage.GetSignedUrlAsync(
            blobKey ?? throw new NotFoundException($"Document '{request.DocType}' not found on KycRecord {request.RecordId}."),
            TimeSpan.FromMinutes(5), ct);

        // VER-R08: audit every document view — LOG-04: do NOT include the URL in the audit payload
        await uow.BeginAsync(ct);
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "verification.document_viewed",
            Module: "Verification",
            EntityId: record.Id,
            EntityType: "KycRecord",
            ActorId: request.ActorId,
            CityId: null,
            Reason: null,
            ChangedFields: new Dictionary<string, ChangedField>
            {
                ["docType"] = new ChangedField(null, request.DocType),
            }
        ), ct);

        await uow.SaveChangesAsync(ct);
        await uow.CommitAsync(ct);

        // LOG-04: return URI to caller but never log it
        return signedUrl;
    }
}
