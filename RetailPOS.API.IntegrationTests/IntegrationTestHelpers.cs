using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace RetailPOS.API.IntegrationTests;

internal static class IntegrationJson
{
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
    };
}

internal sealed record ProductRowDto(
    Guid Id,
    string Name,
    string Barcode,
    decimal Price,
    int StockQuantity);

internal sealed record SaleRowDto(string SyncStatus);

internal sealed record SyncSalesApiResponse(string Message, int Synced, int Failed);

internal sealed record SyncStatusApiRow(string SyncStatus, int SyncAttempts);

internal static class SaleFlowSeed
{
    public static async Task<string> SeedOneProductOneSale(HttpClient client)
    {
        var sfx = Guid.NewGuid().ToString("N")[..8];
        var p = await PostProduct(client, $"Item-{sfx}", $"B-{sfx}", 10m, 10);
        await PostSale(client, p.Id, 1, $"B-{sfx}");
        return sfx;
    }

    public static async Task<string> SeedThreeProductsFiveSales(HttpClient client)
    {
        var sfx = Guid.NewGuid().ToString("N")[..8];
        var jeans = await PostProduct(
            client, $"Jeans-{sfx}", $"J-{sfx}", 49.99m, 20);
        var shirt = await PostProduct(
            client, $"Shirt-{sfx}", $"S-{sfx}", 29.99m, 30);
        var polo = await PostProduct(
            client, $"Polo-{sfx}", $"P-{sfx}", 34.99m, 25);

        await PostSale(client, jeans.Id, 2, $"J-{sfx}");
        await PostSale(client, jeans.Id, 1, $"J-{sfx}");
        await PostSale(client, shirt.Id, 2, $"S-{sfx}");
        await PostSale(client, shirt.Id, 1, $"S-{sfx}");
        await PostSale(client, polo.Id, 1, $"P-{sfx}");
        return sfx;
    }

    private static async Task<ProductRowDto> PostProduct(
        HttpClient client,
        string name, string barcode, decimal price, int stockQuantity)
    {
        var response = await client.PostAsJsonAsync(
            "/api/products",
            new { name, barcode, price, stockQuantity });
        if (response.StatusCode != HttpStatusCode.Created)
        {
            throw new InvalidOperationException(
                $"POST product failed: {response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        }
        var created = await response.Content.ReadFromJsonAsync<ProductRowDto>(IntegrationJson.Options);
        return created ?? throw new InvalidOperationException("Empty product body");
    }

    private static async Task PostSale(
        HttpClient client, Guid productId, int quantity, string barcode)
    {
        var response = await client.PostAsJsonAsync(
            "/api/sales",
            new { productId, quantity, barcode });
        if (response.StatusCode != HttpStatusCode.Created)
        {
            throw new InvalidOperationException(
                $"POST sale failed: {response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        }
    }
}
