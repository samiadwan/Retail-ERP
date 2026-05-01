using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RetailPOS.API.Data;
using RetailPOS.API.Models;
using Xunit;

namespace RetailPOS.API.IntegrationTests;

/// <summary>
/// S6.1 — seed three products, record five sales, assert local persistence + stock decrement.
/// </summary>
public class S6_1_SaleFlowTests : IDisposable
{
    private readonly RetailPosApiFactory _factory;
    private readonly HttpClient _client;

    public S6_1_SaleFlowTests()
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
    public async Task Five_sales_leave_pending_sync_and_correct_stock()
    {
        var sfx = await SaleFlowSeed.SeedThreeProductsFiveSales(_client);

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LocalDbContext>();
            var sales = await db.Sales.AsNoTracking().ToListAsync();
            Assert.Equal(5, sales.Count);
            Assert.All(sales, s => Assert.Equal(SyncStatus.Pending, s.SyncStatus));
        }

        var apiSales = await _client.GetFromJsonAsync<SaleRowDto[]>(
            "/api/sales", IntegrationJson.Options);
        Assert.NotNull(apiSales);
        Assert.Equal(5, apiSales!.Length);
        Assert.All(apiSales, s => Assert.Equal("Pending", s.SyncStatus));

        var products = await _client.GetFromJsonAsync<ProductRowDto[]>(
            "/api/products", IntegrationJson.Options);
        Assert.NotNull(products);
        var byBarcode = products!.ToDictionary(p => p.Barcode, p => p.StockQuantity);

        Assert.Equal(17, byBarcode[$"J-{sfx}"]);
        Assert.Equal(27, byBarcode[$"S-{sfx}"]);
        Assert.Equal(24, byBarcode[$"P-{sfx}"]);
    }
}
