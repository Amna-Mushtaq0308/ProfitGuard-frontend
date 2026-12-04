
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.Category;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryService.GetCategoriesAsync();

            return Ok(categories);
        }

        // GET: api/Categories/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
            {
                return NotFound("Category not found");
            }

            return Ok(category);
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryCreatedto dto)
        {
            var category = await _categoryService.CreateCategoryAsync(dto);

            return Ok(category);
        }

        // PUT: api/Categories/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id, CategoryUpdatedto dto)
        {
            var category = await _categoryService.UpdateCategoryAsync(id, dto);

            if (category == null)
            {
                return NotFound("Category not found");
            }

            return Ok(category);
        }

        // DELETE: api/Categories/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var deleted = await _categoryService.DeleteCategoryAsync(id);

            if (!deleted)
            {
                return NotFound("Category not found");
            }

            return Ok("Category deleted successfully");
        }
    }
}
