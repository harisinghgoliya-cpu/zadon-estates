using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Modules.Admin.Application.Queries.GetCities;
using ZadonEstates.Modules.Admin.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Commands.CreateCity;

/// <summary>ADM-R01, ADM-R05: Admin creates a city.</summary>
internal sealed partial class CreateCityCommandHandler(
    IAdminDbContext db,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<CreateCityCommandHandler> logger)
    : ICommandHandler<CreateCityCommand, CityDto>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "City created. Module=Admin Operation=CreateCity CityId={CityId} ActorId={ActorId}")]
    private static partial void LogCityCreated(ILogger logger, Guid cityId, Guid actorId);

    public async Task<CityDto> Handle(CreateCityCommand request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        var city = City.Create(request.Name, request.NameHi, request.Lat, request.Lng, request.PinCodePrefix, now);

        db.Cities.Add(city);

        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "CITY_CREATED",
            Module: "Admin",
            EntityId: city.Id,
            EntityType: "City",
            ActorId: request.ActorId,
            CityId: city.Id,
            Reason: null
        ), cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        LogCityCreated(logger, city.Id, request.ActorId);

        return new CityDto(city.Id, city.Name, city.NameHi, city.State, city.IsActive);
    }
}
