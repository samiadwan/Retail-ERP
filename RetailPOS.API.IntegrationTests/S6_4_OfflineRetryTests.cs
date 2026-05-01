using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailPOS.API.Data;
using RetailPOS.API.Models;
using RetailPOS.API.Services.Interfaces;
using Xunit;

namespace RetailPOS.API.IntegrationTests;

/// <summary>
/// S6.4 — simulated central outage, retry exhaustion, recovery after host restart + retry endpoint.
/// </summary>
public class S6_4_OfflineRetryTests
{
    private sealed class ThrowingCentralGuard : ICentralDatabaseGuard
    {
        public Task EnsureCentralWritableAsync(CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Simulated central ERP offline.");
    }

    [Fact]
    public async Task Sales_api_stays_available_when_central_push_simulated_offline()
    {
        await using var factory = new RetailPosApiFactory(o =>
        {
            o.CentralGuard = new ThrowingCentralGuard();
        });
        var client = factory.CreateClient();

        await SaleFlowSeed.SeedOneProductOneSale(client);

        var sales = await client.GetFromJsonAsync<SaleRowDto[]>("/api/sales", IntegrationJson.Options);
        Assert.NotNull(sales);
        Assert.Single(sales!);
        Assert.Equal("Pending", sales[0].SyncStatus);
    }

    [Fact]
    public async Task Three_syncs_exhaust_retries_and_mark_sale_failed()
    {
        await using var factory = new RetailPosApiFactory(o =>
        {
            o.CentralGuard = new ThrowingCentralGuard();
        });
        var client = factory.CreateClient();
        await SaleFlowSeed.SeedOneProductOneSale(client);

        for (var i = 0; i < 3; i++)
        {
            var res = await client.PostAsJsonAsync("/api/sync/sync-sales", new { });
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        }

        var status = await client.GetFromJsonAsync<SyncStatusApiRow[]>(
            "/api/sync/status", IntegrationJson.Options);
        Assert.NotNull(status);
        Assert.Single(status!);
        Assert.Equal("Failed", status[0].SyncStatus);
        Assert.Equal(3, status[0].SyncAttempts);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
            var row = await db.Sales.AsNoTracking().SingleAsync();
            Assert.Equal(SyncStatus.Failed, row.SyncStatus);
            Assert.Equal(3, row.SyncAttempts);
        }
    }

    [Fact]
    public async Task Failed_sale_recovers_after_new_host_and_retry_failed_endpoint()
    {
        var local = Path.Combine(Path.GetTempPath(), $"s64-local-{Guid.NewGuid():N}.db");
        var central1 = Path.Combine(Path.GetTempPath(), $"s64-c1-{Guid.NewGuid():N}.db");
        var central2 = Path.Combine(Path.GetTempPath(), $"s64-c2-{Guid.NewGuid():N}.db");
        try
        {
            await using (var f1 = new RetailPosApiFactory(o =>
            {
                o.LocalDbPath = local;
                o.CentralDbPath = central1;
                o.CentralGuard = new ThrowingCentralGuard();
                o.RetainDatabasesOnDispose = true;
            }))
            {
                var c = f1.CreateClient();
                await SaleFlowSeed.SeedOneProductOneSale(c);
                for (var i = 0; i < 3; i++)
                {
                    await c.PostAsJsonAsync("/api/sync/sync-sales", new { });
                }
            }

            await using (var f2 = new RetailPosApiFactory(o =>
            {
                o.LocalDbPath = local;
                o.CentralDbPath = central2;
                o.RetainDatabasesOnDispose = true;
            }))
            {
                var c = f2.CreateClient();
                var retry = await c.PostAsJsonAsync("/api/sync/retry-failed", new { });
                Assert.Equal(HttpStatusCode.OK, retry.StatusCode);

                var st = await c.GetFromJsonAsync<SyncStatusApiRow[]>(
                    "/api/sync/status", IntegrationJson.Options);
                Assert.NotNull(st);
                Assert.Single(st!);
                Assert.Equal("Synced", st[0].SyncStatus);

                await using (var scope = f2.Services.CreateAsyncScope())
                {
                    var central = scope.ServiceProvider.GetRequiredService<CentralDbContext>();
                    Assert.Equal(1, await central.SyncedSales.AsNoTracking().CountAsync());
                }
            }
        }
        finally
        {
            TryDel(local);
            TryDel(central1);
            TryDel(central2);
        }
    }

    [Fact]
    public async Task Background_worker_retries_until_failed_when_interval_short()
    {
        await using var factory = new RetailPosApiFactory(o =>
        {
            o.CentralGuard = new ThrowingCentralGuard();
            o.RemoveHostedServices = false;
            o.BackgroundSyncIntervalSeconds = 1;
        });
        var client = factory.CreateClient();
        await SaleFlowSeed.SeedOneProductOneSale(client);

        for (var i = 0; i < 40; i++)
        {
            await Task.Delay(250);
            var st = await client.GetFromJsonAsync<SyncStatusApiRow[]>(
                "/api/sync/status", IntegrationJson.Options);
            Assert.NotNull(st);
            Assert.Single(st!);
            if (st[0].SyncStatus == "Failed")
            {
                Assert.Equal(3, st[0].SyncAttempts);
                return;
            }
        }

        Assert.Fail("Expected Failed within ~10s of background ticks at 1s interval.");
    }

    private static void TryDel(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Best-effort.
        }
    }
}
