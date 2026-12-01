using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Verification.Application.Commands.ApproveKyc;

/// <summary>VER-R06, VER-R09, AUD-05</summary>
internal sealed partial class ApproveKycCommandHandler(
    IKycRepository kycRepo,
    IVerificationUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<ApproveKycCommandHandler> logger)
    : ICommandHandler<ApproveKycCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "KYC approved. Module=Verification Operation=ApproveKyc RecordId={RecordId} AdminId={AdminId}")]
    private static partial void LogApproved(ILogger logger, Guid recordId, Guid adminId);

    public async Task Handle(ApproveKycCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        await uow.BeginAsync(ct);

        var record = await kycRepo.FindByIdAsync(request.RecordId, ct)
            ?? throw new NotFoundException($"KycRecord {request.RecordId} not found.");

        // VER-R06: throws VER_INVALID_STATE_TRANSITION if not PendingKyc
        record.Approve(request.AdminId, request.Note, now);

        // AUD-05: admin action with mandatory reason
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "verification.kyc_approved",
            Module: "Verification",
            EntityId: record.Id,
            EntityType: "KycRecord",
            ActorId: request.AdminId,
            CityId: null,
            Reason: request.Note
        ), ct);

        // Stage notification for user
        outboxWriter.Stage("kyc.approved", new
        {
            userId = record.UserId.ToString(),
            kycRecordId = record.Id.ToString(),
            approvedAt = now,
        });

        await uow.SaveChangesAsync(ct);
        await uow.CommitAsync(ct);

        LogApproved(logger, record.Id, request.AdminId);
    }
}
