using Microsoft.EntityFrameworkCore;

namespace ZadonEstates.Modules.Listings.Infrastructure.Persistence;

/// <summary>
/// Read-only cross-schema DbContext that exposes admin.cities for the Listings module.
/// Cross-module DB reads are limited to read-only projections via dedicated read contexts
/// (GEN-ARC-03: modules own their own schema; this context adds no write capability).
/// </summary>
internal sealed class CityReadDbContext(DbContextOptions<CityReadDbContext> options) : DbContext(options)
{
    public DbSet<CityReadModel> Cities => Set<CityReadModel>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<CityReadModel>(e =>
        {
            e.ToTable("cities", "admin");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Latitude).HasColumnName("latitude");
            e.Property(x => x.Longitude).HasColumnName("longitude");
        });
    }
}

/// <summary>Minimal projection of admin.cities used for boundary validation only.</summary>
internal sealed class CityReadModel
{
    public Guid Id { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
