using RetailPOS.API.Models;
using RetailPOS.API.Models.DTOs;
using RetailPOS.API.Repositories.Interfaces;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Services;

public class SaleService(ISaleRepository saleRepo, IProductRepository productRepo) : ISaleService
{
    public Task<IEnumerable<Sale>> GetAllAsync() => saleRepo.GetAllAsync();

    public async Task<Sale> CreateAsync(CreateSaleDto dto)
    {
        var product = await productRepo.GetByIdAsync(dto.ProductId)
            ?? throw new KeyNotFoundException($"Product {dto.ProductId} not found.");

        if (product.StockQuantity < dto.Quantity)
            throw new InvalidOperationException("Insufficient stock.");

        product.StockQuantity -= dto.Quantity;
        await productRepo.UpdateAsync(product);

        var sale = new Sale
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Barcode = product.Barcode,
            Quantity = dto.Quantity,
            UnitPrice = product.Price,
            TotalPrice = product.Price * dto.Quantity,
            SyncStatus = SyncStatus.Pending
        };

        return await saleRepo.CreateAsync(sale);
    }
}
