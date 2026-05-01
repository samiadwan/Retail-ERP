using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Models;

namespace RetailPOS.API.Data;

/// <summary>
/// Simulated central ERP SQLite database — stores one <see cref="SyncedSale"/> row per
/// successfully synced local sale. Backed by <c>central.db</c>; file is created on first
/// run by <c>EnsureCreated</c>.
/// <para>
/// The unique index on <see cref="SyncedSale.Id"/> is the DB-level guarantee that a
/// duplicate push of the same sale is a no-op. The <see cref="Id"/> value is carried
/// over from the originating local <c>Sale.Id</c>.
/// </para>
/// </summary>
public class CentralDbContext(DbContextOptions<CentralDbContext> options) : DbContext(options)
{
    public DbSet<SyncedSale> SyncedSales => Set<SyncedSale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SyncedSale>()
            .HasIndex(s => s.Id)
            .IsUnique();
    }
}
