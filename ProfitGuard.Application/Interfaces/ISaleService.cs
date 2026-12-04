using ProfitGuard.Application.DTOs.Sales;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface ISaleService
    {
        Task<List<Sale>> GetSalesAsync();

        Task<Sale?> GetSaleByIdAsync(int id);

        Task<Sale> CreateSaleAsync(SaleCreateDto dto);

        Task<Sale?> UpdateSaleAsync(
            int id,
            SaleUpdateDto dto);

        Task<bool> DeleteSaleAsync(int id);
    }
}