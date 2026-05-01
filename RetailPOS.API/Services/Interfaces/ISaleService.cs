using RetailPOS.API.Models;
using RetailPOS.API.Models.DTOs;

namespace RetailPOS.API.Services.Interfaces;

public interface ISaleService
{
    Task<IEnumerable<Sale>> GetAllAsync();

    Task<Sale> CreateAsync(CreateSaleDto dto);
}
