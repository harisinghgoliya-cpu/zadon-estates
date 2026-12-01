using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetCities;

internal sealed class GetCitiesQueryHandler(IAdminDbContext db)
    : IQueryHandler<GetCitiesQuery, IReadOnlyList<CityDto>>
{
    public async Task<IReadOnlyList<CityDto>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
    {
        return await db.Cities
            .Where(c => c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new CityDto(c.Id, c.Name, c.NameHi, c.State, c.IsActive))
            .ToListAsync(cancellationToken);
    }
}
