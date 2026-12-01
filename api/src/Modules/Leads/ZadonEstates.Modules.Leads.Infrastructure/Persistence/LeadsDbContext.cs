using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Leads.Domain.Entities;

namespace ZadonEstates.Modules.Leads.Infrastructure.Persistence;

public sealed class LeadsDbContext(DbContextOptions<LeadsDbContext> options) : DbContext(options)
{
    public DbSet<Lead> Leads => Set<Lead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("leads"); // GEN-ARC-03: one schema per module

        modelBuilder.Entity<Lead>(e =>
        {
            e.ToTable("leads");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");

            e.Property(x => x.ListingId).HasColumnName("listing_id").IsRequired();
            e.HasIndex(x => x.ListingId);

            e.Property(x => x.BuyerId).HasColumnName("buyer_id").IsRequired();
            e.HasIndex(x => x.BuyerId);

            // Composite index for LDS-R03 duplicate check
            e.HasIndex(x => new { x.BuyerId, x.ListingId });

            e.Property(x => x.OwnerId).HasColumnName("owner_id").IsRequired();
            e.Property(x => x.AgentId).HasColumnName("agent_id");
            e.Property(x => x.CityId).HasColumnName("city_id").IsRequired();
            e.HasIndex(x => x.CityId);

            // LDS-R04: enum stored as string (GEN-VAL-07)
            e.Property(x => x.Status).HasColumnName("status").HasConversion<string>().IsRequired();
            e.HasIndex(x => x.Status);

            e.Property(x => x.BuyerMessage).HasColumnName("buyer_message").HasMaxLength(500);
            e.Property(x => x.SellerNote).HasColumnName("seller_note").HasMaxLength(1000);
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at").IsRequired();
            e.Property(x => x.ContactedAt).HasColumnName("contacted_at");
            e.Property(x => x.QualifiedAt).HasColumnName("qualified_at");
            e.Property(x => x.ClosedAt).HasColumnName("closed_at");

            // BaseEntity fields
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.CreatedBy).HasColumnName("created_by");
            e.Property(x => x.UpdatedBy).HasColumnName("updated_by");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.Property(x => x.DeletedBy).HasColumnName("deleted_by");

            // GEN-ARC-09: global soft-delete filter
            e.HasQueryFilter(x => !x.IsDeleted);
        });
    }
}
