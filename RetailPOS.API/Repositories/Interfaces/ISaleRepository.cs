using RetailPOS.API.Models;

namespace RetailPOS.API.Repositories.Interfaces;

public interface ISaleRepository
{
    Task<IEnumerable<Sale>> GetAllAsync();

    Task<IEnumerable<Sale>> GetPendingAsync();

    Task<IEnumerable<Sale>> GetFailedAsync();

    Task<Sale> CreateAsync(Sale sale);

    Task UpdateRangeAsync(IEnumerable<Sale> sales);
}
