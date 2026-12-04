
using ProfitGuard.Application.DTOs.Expenses;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repository;

        public ExpenseService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ExpenseResponseDto>> GetAllAsync()
        {
            var expenses = await _repository.GetAllAsync();

            return expenses.Select(e => MapToResponse(e)).ToList();
        }

        public async Task<ExpenseResponseDto?> GetByIdAsync(int id)
        {
            var expense = await _repository.GetByIdAsync(id);

            if (expense == null)
                return null;

            return MapToResponse(expense);
        }

        public async Task<ExpenseResponseDto> CreateAsync(ExpenseCreateDto dto)
        {
            var expense = new Expense
            {
                ExpenseTitle = dto.ExpenseTitle,
                ExpenseCategory = dto.ExpenseCategory,
                Description = dto.Description,
                ExpenseDate = dto.ExpenseDate,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod
            };

            await _repository.AddAsync(expense);

            return MapToResponse(expense);
        }

        public async Task<bool> UpdateAsync(int id, ExpenseUpdateDto dto)
        {
            var expense = await _repository.GetByIdAsync(id);

            if (expense == null)
                return false;

            expense.ExpenseTitle = dto.ExpenseTitle;
            expense.ExpenseCategory = dto.ExpenseCategory;
            expense.Description = dto.Description;
            expense.ExpenseDate = dto.ExpenseDate;
            expense.Amount = dto.Amount;
            expense.PaymentMethod = dto.PaymentMethod;

            await _repository.UpdateAsync(expense);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var expense = await _repository.GetByIdAsync(id);

            if (expense == null)
                return false;

            await _repository.DeleteAsync(expense);

            return true;
        }

        private static ExpenseResponseDto MapToResponse(Expense expense)
        {
            return new ExpenseResponseDto
            {
                ExpenseId = expense.ExpenseId,
                ExpenseTitle = expense.ExpenseTitle,
                ExpenseCategory = expense.ExpenseCategory,
                Description = expense.Description,
                ExpenseDate = expense.ExpenseDate,
                Amount = expense.Amount,
                PaymentMethod = expense.PaymentMethod
            };
        }
    }
}
