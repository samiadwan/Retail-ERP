using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Workers;

public class SyncBackgroundWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<SyncWorkerOptions> syncOptions,
    ILogger<SyncBackgroundWorker> logger) : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(
        Math.Clamp(syncOptions.Value.IntervalSeconds, 1, 86_400));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Sync background worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_interval, stoppingToken);

            using var scope = scopeFactory.CreateScope();
            var syncService = scope.ServiceProvider.GetRequiredService<ISyncService>();

            try
            {
                logger.LogInformation("Background sync starting...");
                var (synced, failed) = await syncService.SyncPendingAsync();
                logger.LogInformation("Background sync done. Synced: {Synced}, Failed: {Failed}", synced, failed);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Background sync encountered an error.");
            }
        }
    }
}
