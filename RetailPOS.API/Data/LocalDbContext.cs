using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Models;

namespace RetailPOS.API.Data;

/// <summary>
/// Local SQLite database for a single outlet — holds <see cref="Product"/> stock
/// and the outlet's <see cref="Sale"/> history (with per-row <see cref="SyncStatus"/>).
/// Backed by <c>local.db</c>; file is created on first run by <c>EnsureCreated</c>.
/// </summary>
public class LocalDbContext(DbContextOptions<LocalDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Barcode)
            .IsUnique();

        modelBuilder.Entity<Sale>()
            .Property(s => s.SyncStatus)
            .HasConversion<int>();
    }
}
