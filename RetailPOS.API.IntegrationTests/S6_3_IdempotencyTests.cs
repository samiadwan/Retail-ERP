using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailPOS.API.Data;
using Xunit;

namespace RetailPOS.API.IntegrationTests;

/// <summary>
/// S6.3 — second sync is a no-op: API returns zeros; central row count unchanged.
/// </summary>
public class S6_3_IdempotencyTests : IDisposable
{
    private readonly RetailPosApiFactory _factory;
    private readonly HttpClient _client;

    public S6_3_IdempotencyTests()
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
    public async Task Second_sync_returns_zeros_and_central_unchanged()
    {
        await SaleFlowSeed.SeedThreeProductsFiveSales(_client);

        var first = await _client.PostAsJsonAsync("/api/sync/sync-sales", new { });
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var firstBody = await first.Content.ReadFromJsonAsync<SyncSalesApiResponse>(
            IntegrationJson.Options);
        Assert.NotNull(firstBody);
        Assert.Equal(5, firstBody!.Synced);
        Assert.Equal(0, firstBody.Failed);

        int centralAfterFirst;
        await using (var scope1 = _factory.Services.CreateAsyncScope())
        {
            var central = scope1.ServiceProvider.GetRequiredService<CentralDbContext>();
            centralAfterFirst = await central.SyncedSales.AsNoTracking().CountAsync();
        }

        Assert.Equal(5, centralAfterFirst);

        var second = await _client.PostAsJsonAsync("/api/sync/sync-sales", new { });
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var secondBody = await second.Content.ReadFromJsonAsync<SyncSalesApiResponse>(
            IntegrationJson.Options);
        Assert.NotNull(secondBody);
        Assert.Equal(0, secondBody!.Synced);
        Assert.Equal(0, secondBody.Failed);

        await using (var scope2 = _factory.Services.CreateAsyncScope())
        {
            var central = scope2.ServiceProvider.GetRequiredService<CentralDbContext>();
            var centralAfterSecond = await central.SyncedSales.AsNoTracking().CountAsync();
            Assert.Equal(centralAfterFirst, centralAfterSecond);
        }
    }
}
