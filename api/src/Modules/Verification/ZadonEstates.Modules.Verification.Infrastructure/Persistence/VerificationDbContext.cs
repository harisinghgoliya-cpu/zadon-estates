using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Verification.Domain.Entities;

namespace ZadonEstates.Modules.Verification.Infrastructure.Persistence;

public sealed class VerificationDbContext(DbContextOptions<VerificationDbContext> options) : DbContext(options)
{
    public DbSet<KycRecord> KycRecords => Set<KycRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("verification"); // GEN-ARC-03: one schema per module

        modelBuilder.Entity<KycRecord>(e =>
        {
            e.ToTable("kyc_records");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            e.HasIndex(x => x.UserId).IsUnique(); // one KYC record per user
            e.Property(x => x.CityId).HasColumnName("city_id");

            // VER-R06: status as string enum
            e.Property(x => x.Status).HasColumnName("status").HasConversion<string>().IsRequired();

            // VER-R02: Aadhaar — only encrypted DigiLocker ref + last 4 digits
            e.Property(x => x.DigiLockerReferenceEncrypted).HasColumnName("digilocker_reference_encrypted");
            e.Property(x => x.AadhaarLastFour).HasColumnName("aadhaar_last_four").HasMaxLength(4);

            // VER-R03: PAN encrypted + hash for lookup
            e.Property(x => x.PanEncrypted).HasColumnName("pan_encrypted");
            e.Property(x => x.PanHash).HasColumnName("pan_hash").HasMaxLength(64);
            e.HasIndex(x => x.PanHash); // lookup by PAN hash

            // VER-R04: RERA
            e.Property(x => x.ReraNumber).HasColumnName("rera_number").HasMaxLength(100);
            e.Property(x => x.ReraVerified).HasColumnName("rera_verified");

            // VER-R07: document blob keys (not URLs)
            e.Property(x => x.AadhaarDocKey).HasColumnName("aadhaar_doc_key").HasMaxLength(500);
            e.Property(x => x.PanDocKey).HasColumnName("pan_doc_key").HasMaxLength(500);

            // VER-R09: admin review fields
            e.Property(x => x.ReviewNote).HasColumnName("review_note").HasMaxLength(1000);
            e.Property(x => x.ReviewedByAdminId).HasColumnName("reviewed_by_admin_id");
            e.Property(x => x.ReviewedAt).HasColumnName("reviewed_at");

            // BaseEntity audit timestamps
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");

            e.HasQueryFilter(x => !x.IsDeleted); // soft-delete filter
        });
    }
}
