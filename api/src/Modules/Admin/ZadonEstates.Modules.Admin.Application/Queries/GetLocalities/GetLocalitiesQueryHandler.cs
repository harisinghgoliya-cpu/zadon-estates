using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetLocalities;

/// <summary>ADM_GetLocalities_ReturnsLocalitiesForCity, ADM_GetLocalities_FiltersActiveOnly.</summary>
internal sealed class GetLocalitiesQueryHandler(IAdminDbContext db)
    : IQueryHandler<GetLocalitiesQuery, IReadOnlyList<LocalityDto>>
{
    public async Task<IReadOnlyList<LocalityDto>> Handle(GetLocalitiesQuery request, CancellationToken cancellationToken)
    {
        var allForCity = await db.Localities
            .Where(l => l.CityId == request.CityId && l.IsActive && !l.IsDeleted)
            .OrderBy(l => l.Name)
            .Select(l => new LocalityDto(l.Id, l.CityId, l.Name, l.NameHi, l.Latitude, l.Longitude))
            .ToListAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(request.SearchText))
        {
            return allForCity;
        }

        // Client-side filter: handles Hindi and English case-insensitive search
        return allForCity
            .Where(l =>
                l.Name.Contains(request.SearchText, StringComparison.OrdinalIgnoreCase) ||
                l.NameHi.Contains(request.SearchText, StringComparison.Ordinal))
            .ToList();
    }
}
