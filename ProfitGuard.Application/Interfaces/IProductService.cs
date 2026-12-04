
using ProfitGuard.Application.DTOs.Product;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetProductsAsync();

        Task<ProductResponseDto?> GetProductByIdAsync(int id);

        Task<Product> AddProductAsync(ProductCreateDto dto);

        Task<Product?> UpdateProductAsync(int id, ProductUpdateDto dto);

        Task<bool> DeleteProductAsync(int id);
    }
}
