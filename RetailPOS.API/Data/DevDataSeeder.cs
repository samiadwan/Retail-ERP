using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Models;

namespace RetailPOS.API.Data;

/// <summary>
/// Optional sample products for local UI demos — controlled by configuration (<c>DemoSeed:Enabled</c>).
/// </summary>
public static class DevDataSeeder
{
    public static async Task SeedSampleProductsIfEmptyAsync(
        LocalDbContext db,
        CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var createdAt = DateTime.UtcNow;
        db.Products.AddRange(
            new Product
            {
                Name = "Twelve Jeans — Slim Fit",
                Barcode = "EAN-JEANS-001",
                Price = 49.99m,
                StockQuantity = 25,
                CreatedAt = createdAt,
            },
            new Product
            {
                Name = "Cotton Crew Shirt",
                Barcode = "EAN-SHIRT-002",
                Price = 24.99m,
                StockQuantity = 40,
                CreatedAt = createdAt,
            },
            new Product
            {
                Name = "Polo Neck — Navy",
                Barcode = "EAN-POLO-003",
                Price = 34.50m,
                StockQuantity = 18,
                CreatedAt = createdAt,
            },
            new Product
            {
                Name = "Canvas Tote Bag",
                Barcode = "DEMO-TOTE-99",
                Price = 15.00m,
                StockQuantity = 60,
                CreatedAt = createdAt,
            });

        await db.SaveChangesAsync(cancellationToken);
    }
}
