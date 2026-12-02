using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetLocalities;

/// <summary>Returns active localities for a city, optionally filtered by search text. ADM-R05, ADM-R06, SRC-R09.</summary>
public sealed record GetLocalitiesQuery(Guid CityId, string? SearchText) : IQuery<IReadOnlyList<LocalityDto>>;

public sealed record LocalityDto(Guid Id, Guid CityId, string Name, string NameHi, double Lat, double Lng);
