
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.DTOs.ProfitAnalysis;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class ProfitAnalysisRepository : IProfitAnalysisRepository
    {
        private readonly ApplicationDbContext _context;

        public ProfitAnalysisRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Get total sales revenue
        public async Task<decimal> GetTotalRevenueAsync(
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query = _context.Sales.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(s => s.SaleDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(s => s.SaleDate < endDate.Value);

            return await query.SumAsync(
                s => (decimal?)s.TotalAmount) ?? 0;
        }

        // 2. Get sales and product cost data
        public async Task<List<SalesProfitData>> GetSalesDataAsync(
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query =
                from sale in _context.Sales
                from item in sale.Items
                join product in _context.Product
                    on item.ProductId equals product.ProductId
                select new
                {
                    Sale = sale,
                    Item = item,
                    Product = product
                };

            if (startDate.HasValue)
            {
                query = query.Where(x =>
                    x.Sale.SaleDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(x =>
                    x.Sale.SaleDate < endDate.Value);
            }

            return await query.Select(x => new SalesProfitData
            {
                ProductId = x.Product.ProductId,
                ProductName = x.Product.ProductName,
                Quantity = x.Item.Quantity,
                Revenue = x.Item.TotalAmount,
                Cost = x.Item.Quantity * x.Product.PurchasePrice,
                Month = x.Sale.SaleDate.Month
            }).ToListAsync();
        }

        // 3. Get operational expenses
        public async Task<List<ExpenseProfitData>> GetExpenseDataAsync(
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query = _context.Expenses.AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(e =>
                    e.ExpenseDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(e =>
                    e.ExpenseDate < endDate.Value);
            }

            return await query.Select(e => new ExpenseProfitData
            {
                Amount = e.Amount,
                Month = e.ExpenseDate.Month
            }).ToListAsync();
        }

        // 4. Get all products
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Product.ToListAsync();
        }
    }
}

