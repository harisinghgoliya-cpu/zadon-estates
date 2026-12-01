using Microsoft.EntityFrameworkCore;

namespace ZadonEstates.Modules.Leads.Infrastructure.Services;

/// <summary>
/// Read-only DB context for querying the listings.listings table from the Leads module.
/// GEN-ARC-05 exception: same physical DB, read-only cross-schema select only.
/// No migrations here — the listings schema is owned by ListingsModule.
/// </summary>
internal sealed class ListingsReadDbContext(DbContextOptions<ListingsReadDbContext> options) : DbContext(options)
{
    public DbSet<ListingReadRow> Listings => Set<ListingReadRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ListingReadRow>(e =>
        {
            e.ToTable("listings", "listings"); // listings.listings schema
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OwnerId).HasColumnName("owner_id");
            e.Property(x => x.AgentId).HasColumnName("agent_id");
            e.Property(x => x.CityId).HasColumnName("city_id");
            e.Property(x => x.Title).HasColumnName("title");
            e.Property(x => x.Status).HasColumnName("status");
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            // Global filter: skip soft-deleted listings
            e.HasQueryFilter(x => !x.IsDeleted);
            // Read-only: no migrations, no row version tracking
            e.ToTable(tb => tb.ExcludeFromMigrations());
        });
    }
}

/// <summary>
/// Minimal projection of a Listing row — read-only, no domain methods.
/// LDS-R08: does not expose phone or email.
/// </summary>
internal sealed class ListingReadRow
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public Guid? AgentId { get; set; }
    public Guid CityId { get; set; }
    public string Title { get; set; } = default!;
    public string Status { get; set; } = default!;
    public bool IsDeleted { get; set; }
}
