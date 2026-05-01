using Microsoft.AspNetCore.Mvc;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController(ISyncService syncService) : ControllerBase
{
    /// <summary>
    /// Triggers manual sync of all pending sales to the central ERP.
    /// Idempotent — safe to call multiple times.
    /// </summary>
    [HttpPost("sync-sales")]
    public async Task<IActionResult> SyncSales()
    {
        var (synced, failed) = await syncService.SyncPendingAsync();
        return Ok(new
        {
            message = $"Sync complete. Synced: {synced}, Failed: {failed}",
            synced,
            failed
        });
    }

    [HttpPost("retry-failed")]
    public async Task<IActionResult> RetryFailed()
    {
        await syncService.RetryFailedAsync();
        return Ok(new { message = "Retry pass complete." });
    }

    /// <summary>Returns sync status summary of all sales.</summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus([FromServices] ISaleService saleService)
    {
        var sales = await saleService.GetAllAsync();
        return Ok(sales.Select(s => new
        {
            s.Id,
            s.ProductName,
            s.TotalPrice,
            s.Timestamp,
            SyncStatus = s.SyncStatus.ToString(),
            s.SyncAttempts
        }));
    }
}
