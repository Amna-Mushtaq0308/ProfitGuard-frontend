
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface IExpenseRepository
    {
        Task<List<Expense>> GetAllAsync();

        Task<Expense?> GetByIdAsync(int id);

        Task AddAsync(Expense expense);

        Task UpdateAsync(Expense expense);

        Task DeleteAsync(Expense expense);
    }
}
