
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ExpenseRepository(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<Expense>> GetAllAsync()
        {
            return await _context.Expenses
                .Where(e => e.BusinessOwnerId == _currentUser.UserId)
                .ToListAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _context.Expenses
                .FirstOrDefaultAsync(e =>
                    e.ExpenseId == id &&
                    e.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task AddAsync(Expense expense)
        {
            expense.BusinessOwnerId = _currentUser.UserId;

            await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Expense expense)
        {
            var existingExpense = await _context.Expenses
                .FirstOrDefaultAsync(e =>
                    e.ExpenseId == expense.ExpenseId &&
                    e.BusinessOwnerId == _currentUser.UserId);

            if (existingExpense == null)
                throw new KeyNotFoundException("Expense not found.");

            existingExpense.ExpenseTitle = expense.ExpenseTitle;
            existingExpense.ExpenseCategory = expense.ExpenseCategory;
            existingExpense.Description = expense.Description;
            existingExpense.ExpenseDate = expense.ExpenseDate;
            existingExpense.Amount = expense.Amount;
            existingExpense.PaymentMethod = expense.PaymentMethod;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Expense expense)
        {
            var existingExpense = await _context.Expenses
                .FirstOrDefaultAsync(e =>
                    e.ExpenseId == expense.ExpenseId &&
                    e.BusinessOwnerId == _currentUser.UserId);

            if (existingExpense == null)
                throw new KeyNotFoundException("Expense not found.");

            _context.Expenses.Remove(existingExpense);
            await _context.SaveChangesAsync();
        }
    }
}
