
using ProfitGuard.Application.DTOs.Expenses;

namespace ProfitGuard.Application.Interfaces
{
    public interface IExpenseService
    {
        Task<List<ExpenseResponseDto>> GetAllAsync();

        Task<ExpenseResponseDto?> GetByIdAsync(int id);

        Task<ExpenseResponseDto> CreateAsync(ExpenseCreateDto dto);

        Task<bool> UpdateAsync(int id, ExpenseUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}

