
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public CategoryRepository(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .Where(c => c.BusinessOwnerId == _currentUser.UserId)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == id &&
                    c.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<Category?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == id &&
                    c.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<Category> AddAsync(Category category)
        {
            category.BusinessOwnerId = _currentUser.UserId;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category;
        }

        public async Task UpdateAsync(Category category)
        {
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == category.CategoryId &&
                    c.BusinessOwnerId == _currentUser.UserId);

            if (existingCategory == null)
                throw new KeyNotFoundException("Category not found.");

            existingCategory.CategoryName = category.CategoryName;
            existingCategory.Description = category.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Category category)
        {
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.CategoryId == category.CategoryId &&
                    c.BusinessOwnerId == _currentUser.UserId);

            if (existingCategory == null)
                throw new KeyNotFoundException("Category not found.");

            _context.Categories.Remove(existingCategory);
            await _context.SaveChangesAsync();
        }
    }
}
