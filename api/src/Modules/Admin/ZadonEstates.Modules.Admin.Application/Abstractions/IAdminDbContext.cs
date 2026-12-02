using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Admin.Domain.Entities;

namespace ZadonEstates.Modules.Admin.Application.Abstractions;

/// <summary>
/// Read/write interface for the Admin module's EF context.
/// Keeps Application independent of EF Core's concrete DbContext (GEN-ARC-02).
/// </summary>
public interface IAdminDbContext
{
    DbSet<City> Cities { get; }
    DbSet<Locality> Localities { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
