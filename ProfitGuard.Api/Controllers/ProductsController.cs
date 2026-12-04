
using Microsoft.AspNetCore.Mvc;
using ProfitGuard.Application.DTOs.Product;
using ProfitGuard.Application.Interfaces;

namespace ProfitGuard.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProductsAsync();

            return Ok(products);
        }

        // GET: api/Products/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                return NotFound("Product not found");
            }

            return Ok(product);
        }

        // POST: api/Products
        [HttpPost]
        public async Task<IActionResult> AddProduct(ProductCreateDto dto)
        {
            var product = await _productService.AddProductAsync(dto);

            return Ok(product);
        }

        // PUT: api/Products/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id, ProductUpdateDto dto)
        {
            var product = await _productService.UpdateProductAsync(id, dto);

            if (product == null)
            {
                return NotFound("Product not found.");
            }

            return Ok(product);
        }

        // DELETE: api/Products/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteProductAsync(id);

            if (!deleted)
            {
                return NotFound("Product not found.");
            }

            return Ok("Product deleted successfully.");
        }
    }
}
