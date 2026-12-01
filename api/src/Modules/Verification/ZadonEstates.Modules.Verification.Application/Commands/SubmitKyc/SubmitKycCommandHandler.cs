using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Modules.Verification.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Verification.Application.Commands.SubmitKyc;

/// <summary>
/// VER-R02, VER-R03, VER-R06, VER-R07, VER-R10, AUD-01, GEN-ARC-07
/// </summary>
internal sealed partial class SubmitKycCommandHandler(
    IKycRepository kycRepo,
    IVerificationUnitOfWork uow,
    IDocumentCryptoService crypto,
    IDocumentStorageService storage,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<SubmitKycCommandHandler> logger)
    : ICommandHandler<SubmitKycCommand>
{
    // LOG-04: log only IDs, never PAN/DigiLocker/Aadhaar values
    [LoggerMessage(Level = LogLevel.Information,
        Message = "KYC submitted. Module=Verification Operation=SubmitKyc UserId={UserId} RecordId={RecordId}")]
    private static partial void LogKycSubmitted(ILogger logger, Guid userId, Guid recordId);

    public async Task Handle(SubmitKycCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        await uow.BeginAsync(ct);

        // 1. Find or create KycRecord for the user
        var record = await kycRepo.FindByUserIdAsync(request.ActorId, ct);
        bool isNew = record is null;

        if (isNew)
        {
            // CityId: for now default to Guid.Empty; Sprint 6 wires Identity facade for city lookup
            record = KycRecord.Create(request.ActorId, Guid.Empty, now);
            await kycRepo.AddAsync(record, ct);
        }

        // 2. Encrypt DigiLocker reference — VER-R02
        var encryptedDigiLocker = crypto.Encrypt(request.DigiLockerReference);

        // 3. Encrypt PAN and compute PAN hash for lookup — VER-R03
        var encryptedPan = crypto.Encrypt(request.Pan);
        var panHash = crypto.Hash(request.Pan);

        // 4. Upload docs to blob storage if provided — VER-R07: returns key, not URL
        string? aadhaarDocKey = null;
        if (request.AadhaarDoc is not null && request.AadhaarDocFileName is not null)
        {
            aadhaarDocKey = await storage.UploadAsync(
                request.AadhaarDoc,
                $"kyc/{request.ActorId}/aadhaar/{request.AadhaarDocFileName}",
                "application/octet-stream",
                ct);
        }

        string? panDocKey = null;
        if (request.PanDoc is not null && request.PanDocFileName is not null)
        {
            panDocKey = await storage.UploadAsync(
                request.PanDoc,
                $"kyc/{request.ActorId}/pan/{request.PanDocFileName}",
                "application/octet-stream",
                ct);
        }

        // 5. Transition domain state — VER-R06
        record!.SubmitForReview(
            encryptedDigiLocker,
            request.AadhaarLastFour,
            encryptedPan,
            panHash,
            request.ReraNumber,
            aadhaarDocKey,
            panDocKey,
            now);

        // 6. Write audit — LOG-04: never log PAN/DigiLocker values, only IDs
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "verification.kyc_submitted",
            Module: "Verification",
            EntityId: record.Id,
            EntityType: "KycRecord",
            ActorId: request.ActorId,
            CityId: null,
            Reason: null
        ), ct);

        // 7. Stage outbox event for Notifications — GEN-ARC-07
        outboxWriter.Stage("kyc.submitted", new
        {
            userId = request.ActorId.ToString(),
            kycRecordId = record.Id.ToString(),
            submittedAt = now,
        });

        // 8. Save all (verification + audit + outbox) in one transaction
        await uow.SaveChangesAsync(ct);
        await uow.CommitAsync(ct);

        // LOG-04: log only IDs
        LogKycSubmitted(logger, request.ActorId, record.Id);
    }
}
