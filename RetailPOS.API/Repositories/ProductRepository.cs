using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Data;
using RetailPOS.API.Models;
using RetailPOS.API.Repositories.Interfaces;

namespace RetailPOS.API.Repositories;

public class ProductRepository(LocalDbContext db) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync() =>
        await db.Products.OrderBy(p => p.Name).ToListAsync();

    public async Task<Product?> GetByIdAsync(Guid id) =>
        await db.Products.FindAsync(id);

    public async Task<Product?> GetByBarcodeAsync(string barcode) =>
        await db.Products.FirstOrDefaultAsync(p => p.Barcode == barcode);

    public async Task<Product> CreateAsync(Product product)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync();
    }
}
