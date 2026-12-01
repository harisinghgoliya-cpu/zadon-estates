using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Leads.Application.Commands.UpdateLeadStatus;

/// <summary>
/// LDS-R05: Only listing owner/agent can update lead status.
/// LDS-R04: Allowed transitions — New→Contacted, Contacted→Qualified, any→Closed.
/// </summary>
public sealed record UpdateLeadStatusCommand(
    Guid LeadId,
    Guid ActorId,
    LeadStatusAction Action,
    string? Note) : ICommand;

public enum LeadStatusAction { MarkContacted, Qualify, Close }
