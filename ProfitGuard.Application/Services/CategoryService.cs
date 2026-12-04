
using ProfitGuard.Application.DTOs.Category;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Category> CreateCategoryAsync(CategoryCreatedto dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description
            };

            return await _repository.AddAsync(category);
        }

        public async Task<Category?> UpdateCategoryAsync(
            int id, CategoryUpdatedto dto)
        {
            var category = await _repository.GetByIdForUpdateAsync(id);

            if (category == null)
                return null;

            category.CategoryName = dto.CategoryName;
            category.Description = dto.Description;

            await _repository.UpdateAsync(category);

            return category;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _repository.GetByIdForUpdateAsync(id);

            if (category == null)
                return false;

            await _repository.DeleteAsync(category);

            return true;
        }
    }
}
