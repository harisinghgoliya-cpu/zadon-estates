using Microsoft.EntityFrameworkCore;

namespace ZadonEstates.Shared.Infrastructure.Audit;

public sealed class AuditDbContext(DbContextOptions<AuditDbContext> options) : DbContext(options)
{
    public DbSet<AuditDbEntry> AuditEvents => Set<AuditDbEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("audit");
        modelBuilder.Entity<AuditDbEntry>(e =>
        {
            e.ToTable("audit_events");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.EventName).HasColumnName("event_name").IsRequired();
            e.Property(x => x.Module).HasColumnName("module").IsRequired();
            e.Property(x => x.EntityId).HasColumnName("entity_id");
            e.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            e.Property(x => x.ActorId).HasColumnName("actor_id");
            e.Property(x => x.CityId).HasColumnName("city_id");
            e.Property(x => x.Reason).HasColumnName("reason");
            e.Property(x => x.ChangedFields).HasColumnName("changed_fields")
                .HasColumnType("jsonb");
            e.Property(x => x.IpAddress).HasColumnName("ip_address");
            e.Property(x => x.PreviousHash).HasColumnName("previous_hash");
            e.Property(x => x.Hash).HasColumnName("hash").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
        });
    }
}
