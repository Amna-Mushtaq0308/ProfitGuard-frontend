using System.Data;
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly ApplicationDbContext _context;

        public SaleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL SALES
        public async Task<List<Sale>> GetAllAsync()
        {
            return await _context.Sales
                .Include(s => s.Items)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }

        // GET SALE BY ID
        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.SaleId == id);
        }

        // CREATE SALE
        public async Task<Sale> CreateAsync(Sale sale)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                ValidateItems(sale.Items);

                var requestedQuantities = sale.Items
                    .GroupBy(i => i.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(i => i.Quantity));

                var productIds = requestedQuantities.Keys.ToList();

                var products = await _context.Product
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                if (products.Count != productIds.Count)
                    throw new ArgumentException(
                        "One or more products do not exist.");

                // CHECK STOCK
                foreach (var item in requestedQuantities)
                {
                    var product = products[item.Key];

                    if (product.StockQuantity < item.Value)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for {product.ProductName}. " +
                            $"Available: {product.StockQuantity}, " +
                            $"Requested: {item.Value}");
                    }
                }

                // DEDUCT STOCK
                foreach (var item in requestedQuantities)
                {
                    products[item.Key].StockQuantity -= item.Value;
                }

                // ATTACH PRODUCT NAVIGATION
                foreach (var item in sale.Items)
                {
                    item.Product = products[item.ProductId];
                }

                // UPDATE OLD SALE COLUMNS
                var firstItem = sale.Items.First();

                sale.ProductId = firstItem.ProductId;
                sale.Quantity = firstItem.Quantity;
                sale.SellingPrice = firstItem.SellingPrice;

                sale.TotalAmount =
                    sale.Items.Sum(i => i.TotalAmount);

                sale.StockDeducted = true;

                _context.Sales.Add(sale);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return sale;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // UPDATE SALE
        public async Task<Sale?> UpdateAsync(
            int id,
            Sale updatedSale)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var sale = await _context.Sales
                    .Include(s => s.Items)
                    .FirstOrDefaultAsync(s => s.SaleId == id);

                if (sale == null)
                    return null;

                ValidateItems(updatedSale.Items);

                // GET OLD AND NEW PRODUCT IDS
                var allProductIds = sale.Items
                    .Select(i => i.ProductId)
                    .Union(updatedSale.Items.Select(i => i.ProductId))
                    .Distinct()
                    .ToList();

                var products = await _context.Product
                    .Where(p => allProductIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                if (products.Count != allProductIds.Count)
                    throw new ArgumentException(
                        "One or more products do not exist.");

                // RESTORE OLD STOCK
                if (sale.StockDeducted)
                {
                    var oldQuantities = sale.Items
                        .GroupBy(i => i.ProductId)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Sum(i => i.Quantity));

                    foreach (var item in oldQuantities)
                    {
                        products[item.Key].StockQuantity += item.Value;
                    }
                }

                // CALCULATE NEW QUANTITIES
                var requestedQuantities = updatedSale.Items
                    .GroupBy(i => i.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(i => i.Quantity));

                // CHECK AVAILABLE STOCK
                foreach (var item in requestedQuantities)
                {
                    var product = products[item.Key];

                    if (product.StockQuantity < item.Value)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for {product.ProductName}. " +
                            $"Available: {product.StockQuantity}, " +
                            $"Requested: {item.Value}");
                    }
                }

                // DEDUCT UPDATED STOCK
                foreach (var item in requestedQuantities)
                {
                    products[item.Key].StockQuantity -= item.Value;
                }

                // REMOVE OLD ITEMS
                _context.SaleItems.RemoveRange(sale.Items);
                sale.Items.Clear();

                // ADD UPDATED ITEMS
                foreach (var item in updatedSale.Items)
                {
                    sale.Items.Add(new SaleItem
                    {
                        ProductId = item.ProductId,
                        Product = products[item.ProductId],
                        Quantity = item.Quantity,
                        SellingPrice = item.SellingPrice,
                        TotalAmount = item.Quantity * item.SellingPrice
                    });
                }

                sale.SaleDate = updatedSale.SaleDate;
                sale.StockDeducted = true;

                // UPDATE OLD COLUMNS
                var firstItem = sale.Items.First();

                sale.ProductId = firstItem.ProductId;
                sale.Quantity = firstItem.Quantity;
                sale.SellingPrice = firstItem.SellingPrice;

                sale.TotalAmount =
                    sale.Items.Sum(i => i.TotalAmount);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(id);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // DELETE SALE
        public async Task<bool> DeleteAsync(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var sale = await _context.Sales
                    .Include(s => s.Items)
                    .FirstOrDefaultAsync(s => s.SaleId == id);

                if (sale == null)
                    return false;

                // RESTORE STOCK
                if (sale.StockDeducted)
                {
                    var soldQuantities = sale.Items
                        .GroupBy(i => i.ProductId)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Sum(i => i.Quantity));

                    var productIds = soldQuantities.Keys.ToList();

                    var products = await _context.Product
                        .Where(p => productIds.Contains(p.ProductId))
                        .ToDictionaryAsync(p => p.ProductId);

                    if (products.Count != productIds.Count)
                        throw new InvalidOperationException(
                            "One or more products do not exist.");

                    foreach (var item in soldQuantities)
                    {
                        products[item.Key].StockQuantity += item.Value;
                    }
                }

                // DELETE SALE ITEMS
                _context.SaleItems.RemoveRange(sale.Items);

                // DELETE SALE
                _context.Sales.Remove(sale);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // COMMON VALIDATION
        private static void ValidateItems(
            ICollection<SaleItem> items)
        {
            if (items == null || !items.Any())
                throw new ArgumentException(
                    "At least one product is required.");

            if (items.Any(i =>
                i.ProductId <= 0 ||
                i.Quantity <= 0 ||
                i.SellingPrice <= 0))
            {
                throw new ArgumentException(
                    "Invalid product, quantity or selling price.");
            }
        }
    }
}