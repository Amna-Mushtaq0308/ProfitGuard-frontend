
using ProfitGuard.Application.DTOs.Category;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetCategoriesAsync();

        Task<Category?> GetCategoryByIdAsync(int id);

        Task<Category> CreateCategoryAsync(CategoryCreatedto dto);

        Task<Category?> UpdateCategoryAsync(int id, CategoryUpdatedto dto);

        Task<bool> DeleteCategoryAsync(int id);
    }
}
