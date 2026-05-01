using RetailPOS.API.Models;
using RetailPOS.API.Models.DTOs;
using RetailPOS.API.Repositories.Interfaces;
using RetailPOS.API.Services.Interfaces;

namespace RetailPOS.API.Services;

public class ProductService(IProductRepository repo) : IProductService
{
    public Task<IEnumerable<Product>> GetAllAsync() => repo.GetAllAsync();

    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Barcode = dto.Barcode,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity
        };
        return await repo.CreateAsync(product);
    }
}
