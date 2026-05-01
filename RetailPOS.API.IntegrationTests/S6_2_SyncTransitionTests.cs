using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailPOS.API.Data;
using RetailPOS.API.Models;
using Xunit;

namespace RetailPOS.API.IntegrationTests;

/// <summary>
/// S6.2 — manual sync pushes pending sales to central; status API + central DB match UI.
/// </summary>
public class S6_2_SyncTransitionTests : IDisposable
{
    private readonly RetailPosApiFactory _factory;
    private readonly HttpClient _client;

    public S6_2_SyncTransitionTests()
    {
        _factory = new RetailPosApiFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task Sync_marks_five_sales_synced_and_central_has_five_rows()
    {
        await SaleFlowSeed.SeedThreeProductsFiveSales(_client);

        var syncResponse = await _client.PostAsJsonAsync("/api/sync/sync-sales", new { });
        Assert.Equal(HttpStatusCode.OK, syncResponse.StatusCode);
        var syncBody = await syncResponse.Content.ReadFromJsonAsync<SyncSalesApiResponse>(
            IntegrationJson.Options);
        Assert.NotNull(syncBody);
        Assert.Equal(5, syncBody!.Synced);
        Assert.Equal(0, syncBody.Failed);

        var status = await _client.GetFromJsonAsync<SyncStatusApiRow[]>(
            "/api/sync/status", IntegrationJson.Options);
        Assert.NotNull(status);
        Assert.Equal(5, status!.Length);
        Assert.All(status, r =>
        {
            Assert.Equal("Synced", r.SyncStatus);
            Assert.True(r.SyncAttempts >= 1);
        });

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var local = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
            var localSales = await local.Sales.AsNoTracking().ToListAsync();
            Assert.Equal(5, localSales.Count);
            Assert.All(localSales, s => Assert.Equal(SyncStatus.Synced, s.SyncStatus));

            var central = scope.ServiceProvider.GetRequiredService<CentralDbContext>();
            var count = await central.SyncedSales.AsNoTracking().CountAsync();
            Assert.Equal(5, count);
        }
    }
}
