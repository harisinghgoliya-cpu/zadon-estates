using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Modules.Admin.Application.Queries.GetLocalities;

namespace ZadonEstates.Modules.Admin.Application.Commands.CreateLocality;

/// <summary>Admin creates a locality master-data record. ADM-R01, ADM-R05.</summary>
public sealed record CreateLocalityCommand(
    Guid ActorId,
    Guid CityId,
    string Name,
    string NameHi,
    double Lat,
    double Lng) : ICommand<LocalityDto>;
