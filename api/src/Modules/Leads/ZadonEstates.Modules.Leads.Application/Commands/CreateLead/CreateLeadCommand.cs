using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Leads.Application.Commands.CreateLead;

/// <summary>LDS-R01: Any authenticated user can create a lead on an Active listing.</summary>
public sealed record CreateLeadCommand(
    Guid ListingId,
    Guid ActorId,
    string? Message) : ICommand<LeadDto>;
