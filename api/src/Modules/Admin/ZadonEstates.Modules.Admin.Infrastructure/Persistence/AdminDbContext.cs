using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Modules.Admin.Domain.Entities;

namespace ZadonEstates.Modules.Admin.Infrastructure.Persistence;

/// <summary>
/// EF Core context for the Admin module. Schema: admin.
/// Tables: admin.cities, admin.localities.
/// GEN-ARC-03: only Admin module reads/writes these tables.
/// </summary>
public sealed class AdminDbContext(DbContextOptions<AdminDbContext> options)
    : DbContext(options), IAdminDbContext
{
    public DbSet<City> Cities => Set<City>();
    public DbSet<Locality> Localities => Set<Locality>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("admin");

        modelBuilder.Entity<City>(e =>
        {
            e.ToTable("cities");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.Property(x => x.NameHi).HasColumnName("name_hi").HasMaxLength(100).IsRequired();
            e.Property(x => x.State).HasColumnName("state").HasMaxLength(100).IsRequired();
            e.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            e.Property(x => x.Latitude).HasColumnName("latitude").IsRequired();
            e.Property(x => x.Longitude).HasColumnName("longitude").IsRequired();
            e.Property(x => x.PinCodePrefix).HasColumnName("pin_code_prefix").HasMaxLength(10).IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
            e.Property(x => x.CreatedBy).HasColumnName("created_by");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
            e.Property(x => x.UpdatedBy).HasColumnName("updated_by");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.Property(x => x.DeletedBy).HasColumnName("deleted_by");
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Locality>(e =>
        {
            e.ToTable("localities");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CityId).HasColumnName("city_id").IsRequired();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.Property(x => x.NameHi).HasColumnName("name_hi").HasMaxLength(100).IsRequired();
            e.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            e.Property(x => x.Latitude).HasColumnName("latitude").IsRequired();
            e.Property(x => x.Longitude).HasColumnName("longitude").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
            e.Property(x => x.CreatedBy).HasColumnName("created_by");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
            e.Property(x => x.UpdatedBy).HasColumnName("updated_by");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.Property(x => x.DeletedBy).HasColumnName("deleted_by");
            e.HasIndex(x => new { x.CityId, x.Name }).IsUnique();
        });
    }
}
