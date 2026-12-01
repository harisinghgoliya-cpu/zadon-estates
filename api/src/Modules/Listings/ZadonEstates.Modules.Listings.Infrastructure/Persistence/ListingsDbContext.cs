using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Listings.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Infrastructure.Persistence;

public sealed class ListingsDbContext(DbContextOptions<ListingsDbContext> options) : DbContext(options)
{
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("listings"); // GEN-ARC-03: one schema per module

        modelBuilder.Entity<Listing>(e =>
        {
            e.ToTable("listings");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OwnerId).HasColumnName("owner_id").IsRequired();
            e.HasIndex(x => x.OwnerId);
            e.Property(x => x.CityId).HasColumnName("city_id").IsRequired();
            e.HasIndex(x => x.CityId);
            e.Property(x => x.LocalityId).HasColumnName("locality_id").IsRequired();
            e.Property(x => x.LandmarkId).HasColumnName("landmark_id");
            // LST-R01: enum stored as string (GEN-VAL-07)
            e.Property(x => x.Type).HasColumnName("type").HasConversion<string>().IsRequired();
            // LST-R04: enum stored as string (GEN-VAL-07)
            e.Property(x => x.Status).HasColumnName("status").HasConversion<string>().IsRequired();
            e.HasIndex(x => x.Status);
            // LST-R08
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(2000).IsRequired();
            // LST-R02: price in paise
            e.Property(x => x.PriceInPaise).HasColumnName("price_in_paise").IsRequired();
            // LST-R03: area in sq metres + original
            e.Property(x => x.AreaInSqMetres)
                .HasColumnName("area_in_sq_metres")
                .HasColumnType("decimal(14,4)")
                .IsRequired();
            e.Property(x => x.OriginalAreaValue)
                .HasColumnName("original_area_value")
                .HasColumnType("decimal(14,4)")
                .IsRequired();
            // LST-R03: enum stored as string (GEN-VAL-07)
            e.Property(x => x.OriginalAreaUnit)
                .HasColumnName("original_area_unit")
                .HasConversion<string>()
                .IsRequired();
            e.Property(x => x.AddressLine).HasColumnName("address_line").HasMaxLength(500);
            e.Property(x => x.PhotoCount).HasColumnName("photo_count").IsRequired();
            // LST-R05
            e.Property(x => x.ReraNumber).HasColumnName("rera_number").HasMaxLength(50);
            e.Property(x => x.SubmittedAt).HasColumnName("submitted_at");
            e.Property(x => x.ApprovedAt).HasColumnName("approved_at");
            e.Property(x => x.RejectedAt).HasColumnName("rejected_at");
            e.Property(x => x.RejectionReason).HasColumnName("rejection_reason").HasMaxLength(500);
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

        modelBuilder.Entity<ListingPhoto>(e =>
        {
            e.ToTable("listing_photos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ListingId).HasColumnName("listing_id").IsRequired();
            e.HasIndex(x => x.ListingId);
            // Store blob path not URL (GEN-SEC-04)
            e.Property(x => x.BlobPath).HasColumnName("blob_path").HasMaxLength(500).IsRequired();
            e.Property(x => x.SortOrder).HasColumnName("sort_order").IsRequired();
            e.Property(x => x.IsPrimary).HasColumnName("is_primary").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.CreatedBy).HasColumnName("created_by");
            e.Property(x => x.UpdatedBy).HasColumnName("updated_by");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.Property(x => x.DeletedBy).HasColumnName("deleted_by");
            e.HasQueryFilter(x => !x.IsDeleted);
            e.HasOne<Listing>().WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
