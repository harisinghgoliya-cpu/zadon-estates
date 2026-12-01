using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Admin.Application.Queries.GetLocalities;
using ZadonEstates.Modules.Admin.Domain.Entities;
using ZadonEstates.Modules.Admin.Infrastructure.Persistence;

namespace ZadonEstates.UnitTests.Modules.Admin;

/// <summary>
/// Query handler tests for GetLocalitiesQuery.
/// ADM_GetLocalities_ReturnsLocalitiesForCity
/// ADM_GetLocalities_FiltersActiveOnly
/// </summary>
public class GetLocalitiesQueryHandlerTests
{
    private static AdminDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AdminDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AdminDbContext(options);
    }

    private static readonly Guid SikarId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    private static Locality MakeLocality(Guid cityId, string name, string nameHi, bool isActive = true)
    {
        var loc = Locality.Create(cityId, name, nameHi, 27.6, 75.1, Now);
        // Reflect IsActive for inactive test
        if (!isActive)
        {
            typeof(Locality).GetProperty(nameof(Locality.IsActive))!
                .SetValue(loc, false);
        }
        return loc;
    }

    // ADM_GetLocalities_ReturnsLocalitiesForCity
    [Fact]
    public async Task ADM_GetLocalities_ReturnsLocalitiesForCity()
    {
        // Arrange
        await using var db = CreateInMemoryDb(nameof(ADM_GetLocalities_ReturnsLocalitiesForCity));

        db.Localities.Add(MakeLocality(SikarId, "Piprali Road", "पिपराली रोड"));
        db.Localities.Add(MakeLocality(SikarId, "Station Road", "स्टेशन रोड"));
        db.Localities.Add(MakeLocality(Guid.NewGuid(), "Other City Locality", "अन्य शहर")); // different city
        await db.SaveChangesAsync();

        var handler = new GetLocalitiesQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetLocalitiesQuery(SikarId, null), CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(l => l.Name == "Piprali Road");
        result.Should().Contain(l => l.Name == "Station Road");
        result.Should().AllSatisfy(l => l.CityId.Should().Be(SikarId));
    }

    // ADM_GetLocalities_FiltersActiveOnly
    [Fact]
    public async Task ADM_GetLocalities_FiltersActiveOnly()
    {
        // Arrange
        await using var db = CreateInMemoryDb(nameof(ADM_GetLocalities_FiltersActiveOnly));

        db.Localities.Add(MakeLocality(SikarId, "Nehru Bazar", "नेहरू बाज़ार", isActive: true));

        // Create inactive locality by directly adding with reflection
        var inactive = Locality.Create(SikarId, "Inactive Area", "निष्क्रिय", 27.6, 75.1, Now);
        typeof(Locality).GetProperty(nameof(Locality.IsActive))!.SetValue(inactive, false);
        db.Localities.Add(inactive);

        await db.SaveChangesAsync();

        var handler = new GetLocalitiesQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetLocalitiesQuery(SikarId, null), CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.Should().Contain(l => l.Name == "Nehru Bazar");
        result.Should().NotContain(l => l.Name == "Inactive Area");
    }

    // GetLocalities with search text filters by name
    [Fact]
    public async Task ADM_GetLocalities_WithSearchText_FiltersResults()
    {
        // Arrange
        await using var db = CreateInMemoryDb(nameof(ADM_GetLocalities_WithSearchText_FiltersResults));

        db.Localities.Add(MakeLocality(SikarId, "Piprali Road", "पिपराली रोड"));
        db.Localities.Add(MakeLocality(SikarId, "Station Road", "स्टेशन रोड"));
        db.Localities.Add(MakeLocality(SikarId, "Civil Lines", "सिविल लाइन्स"));
        await db.SaveChangesAsync();

        var handler = new GetLocalitiesQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetLocalitiesQuery(SikarId, "Road"), CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(l => l.Name.Should().Contain("Road"));
    }

    // GetLocalities empty city → returns empty list
    [Fact]
    public async Task ADM_GetLocalities_EmptyCity_ReturnsEmptyList()
    {
        // Arrange
        await using var db = CreateInMemoryDb(nameof(ADM_GetLocalities_EmptyCity_ReturnsEmptyList));

        var handler = new GetLocalitiesQueryHandler(db);

        // Act
        var result = await handler.Handle(new GetLocalitiesQuery(Guid.NewGuid(), null), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }
}
