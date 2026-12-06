
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public ProductRepository(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Product
                .Where(p => p.BusinessOwnerId == _currentUser.UserId)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Product
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p =>
                    p.ProductId == id &&
                    p.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<Product?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Product
                .FirstOrDefaultAsync(p =>
                    p.ProductId == id &&
                    p.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<Product> AddAsync(Product product)
        {
            product.BusinessOwnerId = _currentUser.UserId;

            _context.Product.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task UpdateAsync(Product product)
        {
            var existingProduct = await _context.Product
                .FirstOrDefaultAsync(p =>
                    p.ProductId == product.ProductId &&
                    p.BusinessOwnerId == _currentUser.UserId);

            if (existingProduct == null)
                throw new KeyNotFoundException("Product not found.");

            // Never allow an update to change the owner.
            if (existingProduct != product)
            {
                existingProduct.ProductName = product.ProductName;
                existingProduct.SKU = product.SKU;
                existingProduct.PurchasePrice = product.PurchasePrice;
                existingProduct.SellingPrice = product.SellingPrice;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.OpeningStock = product.OpeningStock;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product)
        {
            var existingProduct = await _context.Product
                .FirstOrDefaultAsync(p =>
                    p.ProductId == product.ProductId &&
                    p.BusinessOwnerId == _currentUser.UserId);

            if (existingProduct == null)
                throw new KeyNotFoundException("Product not found.");

            _context.Product.Remove(existingProduct);
            await _context.SaveChangesAsync();
        }
    }
}
