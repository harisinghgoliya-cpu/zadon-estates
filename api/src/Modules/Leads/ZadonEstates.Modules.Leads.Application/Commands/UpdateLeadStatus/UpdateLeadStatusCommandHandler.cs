using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Leads.Application.Abstractions;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Modules.Leads.Application.Commands.UpdateLeadStatus;

/// <summary>
/// LDS-R05: Only the listing owner/agent can update lead status.
/// LDS-R04: Domain methods enforce valid transitions; throws LDS_INVALID_STATE_TRANSITION.
/// LDS-R07: Audited in same transaction.
/// </summary>
internal sealed partial class UpdateLeadStatusCommandHandler(
    ILeadRepository leadRepo,
    ILeadsUnitOfWork uow,
    IAuditWriter auditWriter,
    IOutboxWriter outboxWriter,
    TimeProvider time,
    ILogger<UpdateLeadStatusCommandHandler> logger)
    : ICommandHandler<UpdateLeadStatusCommand>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Lead status updated. Module=Leads Operation=UpdateLeadStatus LeadId={LeadId} Action={Action} ActorId={ActorId}")]
    private static partial void LogStatusUpdated(ILogger logger, Guid leadId, string action, Guid actorId);

    public async Task Handle(UpdateLeadStatusCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        var lead = await leadRepo.FindByIdAsync(request.LeadId, ct)
            ?? throw new NotFoundException($"Lead {request.LeadId} not found.");

        // LDS-R05: only owner or assigned agent may update status
        if (request.ActorId != lead.OwnerId && request.ActorId != lead.AgentId)
        {
            throw new ForbiddenException("Only the listing owner or assigned agent can update lead status.");
        }

        // LDS-R04: domain method throws LDS_INVALID_STATE_TRANSITION for invalid transitions
        switch (request.Action)
        {
            case LeadStatusAction.MarkContacted:
                lead.MarkContacted(request.Note, now);
                break;
            case LeadStatusAction.Qualify:
                lead.Qualify(request.Note, now);
                break;
            case LeadStatusAction.Close:
                lead.Close(request.Note, now);
                break;
            default:
                throw new DomainValidationException("LDS_INVALID_STATE_TRANSITION",
                    $"Unknown action {request.Action}.");
        }

        // LDS-R07: audit in same transaction (AUD-06)
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LEAD_STATUS_CHANGED",
            Module: "Leads",
            EntityId: lead.Id,
            EntityType: "Lead",
            ActorId: request.ActorId,
            CityId: lead.CityId,
            Reason: null,
            ChangedFields: new Dictionary<string, ChangedField>
            {
                ["status"] = new(request.Action.ToString(), lead.Status.ToString())
            }
        ), ct);

        // GEN-ARC-07: stage outbox event for future Notifications module
        outboxWriter.Stage("lead.status_changed", new
        {
            id = lead.Id.ToString(),
            listingId = lead.ListingId.ToString(),
            buyerId = lead.BuyerId.ToString(),
            ownerId = lead.OwnerId.ToString(),
            newStatus = lead.Status.ToString(),
            actorId = request.ActorId.ToString(),
            changedAt = now,
        });

        await uow.SaveChangesAsync(ct);

        LogStatusUpdated(logger, lead.Id, request.Action.ToString(), request.ActorId);
    }
}
