using RetailPOS.API.Models;

namespace RetailPOS.API.Repositories.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(Guid id);

    Task<Product?> GetByBarcodeAsync(string barcode);

    Task<Product> CreateAsync(Product product);

    Task UpdateAsync(Product product);
}
