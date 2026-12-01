using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Modules.Admin.Application.Queries.GetLocalities;
using ZadonEstates.Modules.Admin.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Admin.Application.Commands.CreateLocality;

/// <summary>ADM-R01, ADM-R05: Admin creates a locality.</summary>
internal sealed partial class CreateLocalityCommandHandler(
    IAdminDbContext db,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<CreateLocalityCommandHandler> logger)
    : ICommandHandler<CreateLocalityCommand, LocalityDto>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Locality created. Module=Admin Operation=CreateLocality LocalityId={LocalityId} CityId={CityId} ActorId={ActorId}")]
    private static partial void LogLocalityCreated(ILogger logger, Guid localityId, Guid cityId, Guid actorId);

    public async Task<LocalityDto> Handle(CreateLocalityCommand request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();

        // Verify city exists (ADM-R05)
        _ = await db.Cities.FindAsync([request.CityId], cancellationToken)
            ?? throw new NotFoundException($"City {request.CityId} not found.");

        var locality = Locality.Create(request.CityId, request.Name, request.NameHi, request.Lat, request.Lng, now);

        db.Localities.Add(locality);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "LOCALITY_CREATED",
            Module: "Admin",
            EntityId: locality.Id,
            EntityType: "Locality",
            ActorId: request.ActorId,
            CityId: request.CityId,
            Reason: null
        ), cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        LogLocalityCreated(logger, locality.Id, locality.CityId, request.ActorId);

        return new LocalityDto(locality.Id, locality.CityId, locality.Name, locality.NameHi, locality.Latitude, locality.Longitude);
    }
}
