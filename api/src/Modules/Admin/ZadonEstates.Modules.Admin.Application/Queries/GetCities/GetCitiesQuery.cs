using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetCities;

/// <summary>Returns all active cities. ADM-R05, public endpoint (no auth required for GET).</summary>
public sealed record GetCitiesQuery : IQuery<IReadOnlyList<CityDto>>;

public sealed record CityDto(Guid Id, string Name, string NameHi, string State, bool IsActive);
