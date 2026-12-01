using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Identity.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Infrastructure.Persistence;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<OtpRecord> OtpRecords => Set<OtpRecord>();
    public DbSet<OtpSendLog> OtpSendLogs => Set<OtpSendLog>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("identity"); // GEN-ARC-03: one schema per module

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PhoneEncrypted).HasColumnName("phone_encrypted").IsRequired(); // GEN-SEC-05
            e.Property(x => x.PhoneHash).HasColumnName("phone_hash").IsRequired().HasMaxLength(64);
            e.HasIndex(x => x.PhoneHash).IsUnique(); // IDN-R04: one account per phone
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(254);
            e.Property(x => x.IsEmailVerified).HasColumnName("is_email_verified");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(60).IsRequired();
            e.Property(x => x.PreferredLanguage).HasColumnName("preferred_language").HasMaxLength(5).IsRequired();
            e.Property(x => x.HomeCityId).HasColumnName("home_city_id");
            e.Property(x => x.Status).HasColumnName("status").HasConversion<string>(); // GEN-VAL-07
            e.Property(x => x.LastSignedInAt).HasColumnName("last_signed_in_at");
            e.Property(x => x.ConsentVersion).HasColumnName("consent_version").HasMaxLength(20);
            e.Property(x => x.ConsentGivenAt).HasColumnName("consent_given_at");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.HasQueryFilter(x => !x.IsDeleted); // GEN-ARC-09: global soft-delete filter
        });

        modelBuilder.Entity<OtpRecord>(e =>
        {
            e.ToTable("otp_records");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PhoneHash).HasColumnName("phone_hash").IsRequired().HasMaxLength(64);
            e.HasIndex(x => new { x.PhoneHash, x.IsUsed });
            e.Property(x => x.OtpHash).HasColumnName("otp_hash").IsRequired().HasMaxLength(64);
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.IsUsed).HasColumnName("is_used");
            e.Property(x => x.FailedAttempts).HasColumnName("failed_attempts");
            e.Property(x => x.LockedUntil).HasColumnName("locked_until");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        });

        modelBuilder.Entity<OtpSendLog>(e =>
        {
            e.ToTable("otp_send_logs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PhoneHash).HasColumnName("phone_hash").IsRequired().HasMaxLength(64);
            e.HasIndex(x => new { x.PhoneHash, x.SentAt });
            e.Property(x => x.SentAt).HasColumnName("sent_at");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.HasIndex(x => x.UserId);
            e.Property(x => x.TokenHash).HasColumnName("token_hash").IsRequired().HasMaxLength(64);
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.Property(x => x.DeviceId).HasColumnName("device_id").IsRequired().HasMaxLength(200);
            e.Property(x => x.DeviceName).HasColumnName("device_name").HasMaxLength(200);
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.IsRevoked).HasColumnName("is_revoked");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
        });
    }
}
