using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Modules.Admin.Application.Queries.GetCities;

namespace ZadonEstates.Modules.Admin.Application.Commands.CreateCity;

/// <summary>Admin creates a city master-data record. ADM-R01, ADM-R05.</summary>
public sealed record CreateCityCommand(
    Guid ActorId,
    string Name,
    string NameHi,
    double Lat,
    double Lng,
    string PinCodePrefix) : ICommand<CityDto>;
