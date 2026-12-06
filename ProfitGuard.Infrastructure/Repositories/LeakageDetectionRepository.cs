
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.DTOs.LeakageDetection;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class LeakageDetectionRepository : ILeakageDetectionRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public LeakageDetectionRepository(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        // Get sales data with product purchase prices
        public async Task<List<LeakageSalesData>> GetSalesDataAsync(
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query =
                from saleItem in _context.SaleItems
                join sale in _context.Sales
                    on saleItem.SaleId equals sale.SaleId
                join product in _context.Product
                    on saleItem.ProductId equals product.ProductId
                where sale.BusinessOwnerId == _currentUser.UserId
                    && product.BusinessOwnerId == _currentUser.UserId
                select new { saleItem, sale, product };

            if (startDate.HasValue)
            {
                query = query.Where(x =>
                    x.sale.SaleDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x =>
                    x.sale.SaleDate < endDate.Value.Date.AddDays(1));
            }

            return await query.Select(x => new LeakageSalesData
            {
                SaleId = x.sale.SaleId,
                SaleDate = x.sale.SaleDate,
                ProductId = x.product.ProductId,
                ProductName = x.product.ProductName,
                Quantity = x.saleItem.Quantity,
                SellingPrice = x.saleItem.SellingPrice,
                PurchasePrice = x.product.PurchasePrice,
                TotalAmount = x.saleItem.Quantity *
                              x.saleItem.SellingPrice,
                TotalCost = x.saleItem.Quantity *
                            x.product.PurchasePrice,
                Profit = x.saleItem.Quantity *
                         (x.saleItem.SellingPrice -
                          x.product.PurchasePrice)
            }).ToListAsync();
        }

        // Get expenses
        public async Task<List<Expense>> GetExpensesAsync(
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query = _context.Expenses
                .Where(x => x.BusinessOwnerId == _currentUser.UserId);

            if (startDate.HasValue)
            {
                query = query.Where(x =>
                    x.ExpenseDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x =>
                    x.ExpenseDate < endDate.Value.Date.AddDays(1));
            }

            return await query.ToListAsync();
        }

        // Get product by ID
        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            return await _context.Product
                .FirstOrDefaultAsync(x =>
                    x.ProductId == productId &&
                    x.BusinessOwnerId == _currentUser.UserId);
        }
       

        // Get overdue purchases
        public async Task<List<Purchase>> GetOverduePurchasesAsync(
            DateTime today)
        {
            return await _context.Purchases
                .Where(x =>
                    x.BusinessOwnerId == _currentUser.UserId &&
                    x.DueDate.HasValue &&
                    x.DueDate.Value.Date < today.Date &&
                    x.PaidAmount < x.TotalAmount)
                .ToListAsync();
        }
    }
}
