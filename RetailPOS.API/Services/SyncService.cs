using Microsoft.EntityFrameworkCore;
using RetailPOS.API.Data;
using RetailPOS.API.Models;
using RetailPOS.API.Repositories.Interfaces;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Services;

public class SyncService(
    ISaleRepository saleRepo,
    CentralDbContext centralDb,
    ICentralDatabaseGuard centralGuard,
    ILogger<SyncService> logger) : ISyncService
{
    private const int MaxRetries = 3;

    public async Task<(int synced, int failed)> SyncPendingAsync()
    {
        var pending = (await saleRepo.GetPendingAsync()).ToList();
        if (pending.Count == 0)
            return (0, 0);

        var synced = 0;
        var failed = 0;

        foreach (var sale in pending)
        {
            sale.SyncAttempts++;
            sale.LastSyncAttemptAt = DateTime.UtcNow;

            try
            {
                await PushToCentralAsync(sale);
                sale.SyncStatus = SyncStatus.Synced;
                synced++;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Sync failed for sale {SaleId}: {Message}", sale.Id, ex.Message);
                sale.SyncStatus = sale.SyncAttempts >= MaxRetries ? SyncStatus.Failed : SyncStatus.Pending;
                failed++;
            }
        }

        await saleRepo.UpdateRangeAsync(pending);
        return (synced, failed);
    }

    public async Task RetryFailedAsync()
    {
        var retryable = (await saleRepo.GetFailedAsync()).ToList();
        if (retryable.Count == 0)
            return;

        foreach (var sale in retryable)
        {
            sale.SyncStatus = SyncStatus.Pending;
            sale.SyncAttempts = 0;
        }

        await saleRepo.UpdateRangeAsync(retryable);
        await SyncPendingAsync();
    }

    private async Task PushToCentralAsync(Sale sale)
    {
        await centralGuard.EnsureCentralWritableAsync();

        var exists = await centralDb.SyncedSales.AnyAsync(s => s.Id == sale.Id);
        if (exists)
            return;

        centralDb.SyncedSales.Add(new SyncedSale
        {
            Id = sale.Id,
            ProductId = sale.ProductId,
            ProductName = sale.ProductName,
            Barcode = sale.Barcode,
            Quantity = sale.Quantity,
            UnitPrice = sale.UnitPrice,
            TotalPrice = sale.TotalPrice,
            SaleTimestamp = sale.Timestamp,
            ReceivedAt = DateTime.UtcNow
        });

        await centralDb.SaveChangesAsync();
    }
}
