using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Data;
using RetailPOS.API.Models;
using RetailPOS.API.Repositories.Interfaces;

namespace RetailPOS.API.Repositories;

public class SaleRepository(LocalDbContext db) : ISaleRepository
{
    public async Task<IEnumerable<Sale>> GetAllAsync() =>
        await db.Sales
            .Include(s => s.Product)
            .OrderByDescending(s => s.Timestamp)
            .ToListAsync();

    public async Task<IEnumerable<Sale>> GetPendingAsync() =>
        await db.Sales
            .Where(s => s.SyncStatus == SyncStatus.Pending)
            .ToListAsync();

    public async Task<IEnumerable<Sale>> GetFailedAsync() =>
        await db.Sales
            .Where(s => s.SyncStatus == SyncStatus.Failed)
            .ToListAsync();

    public async Task<Sale> CreateAsync(Sale sale)
    {
        db.Sales.Add(sale);
        await db.SaveChangesAsync();
        return sale;
    }

    public async Task UpdateRangeAsync(IEnumerable<Sale> sales)
    {
        db.Sales.UpdateRange(sales);
        await db.SaveChangesAsync();
    }
}
