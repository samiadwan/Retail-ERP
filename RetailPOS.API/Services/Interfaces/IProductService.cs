using RetailPOS.API.Models;
using RetailPOS.API.Models.DTOs;

namespace RetailPOS.API.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product> CreateAsync(CreateProductDto dto);
}
