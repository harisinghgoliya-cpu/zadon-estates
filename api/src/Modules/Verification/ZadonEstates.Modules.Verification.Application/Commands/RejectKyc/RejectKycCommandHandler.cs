using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Verification.Application.Commands.RejectKyc;

/// <summary>VER-R06, VER-R09, AUD-05</summary>
internal sealed partial class RejectKycCommandHandler(
    IKycRepository kycRepo,
    IVerificationUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<RejectKycCommandHandler> logger)
    : ICommandHandler<RejectKycCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "KYC rejected. Module=Verification Operation=RejectKyc RecordId={RecordId} AdminId={AdminId}")]
    private static partial void LogRejected(ILogger logger, Guid recordId, Guid adminId);

    public async Task Handle(RejectKycCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        await uow.BeginAsync(ct);

        var record = await kycRepo.FindByIdAsync(request.RecordId, ct)
            ?? throw new NotFoundException($"KycRecord {request.RecordId} not found.");

        // VER-R06: throws VER_INVALID_STATE_TRANSITION if not PendingKyc
        record.Reject(request.AdminId, request.Reason, now);

        // AUD-05: admin action with mandatory reason
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "verification.kyc_rejected",
            Module: "Verification",
            EntityId: record.Id,
            EntityType: "KycRecord",
            ActorId: request.AdminId,
            CityId: null,
            Reason: request.Reason
        ), ct);

        // Stage notification for user
        outboxWriter.Stage("kyc.rejected", new
        {
            userId = record.UserId.ToString(),
            kycRecordId = record.Id.ToString(),
            reason = request.Reason,
            rejectedAt = now,
        });

        await uow.SaveChangesAsync(ct);
        await uow.CommitAsync(ct);

        LogRejected(logger, record.Id, request.AdminId);
    }
}
