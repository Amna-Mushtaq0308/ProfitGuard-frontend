using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface ISaleRepository
    {
        Task<List<Sale>> GetAllAsync();

        Task<Sale?> GetByIdAsync(int id);

        Task<Sale> CreateAsync(Sale sale);

        Task<Sale?> UpdateAsync(int id, Sale updatedSale);

        Task<bool> DeleteAsync(int id);
    }
}