namespace RetailPOS.API.Services.Interfaces;

public interface ISyncService
{
    Task<(int synced, int failed)> SyncPendingAsync();

    Task RetryFailedAsync();
}
