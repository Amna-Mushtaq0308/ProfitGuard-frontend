
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly ApplicationDbContext _context;

        public PurchaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all purchases
        public async Task<List<Purchase>> GetAllAsync()
        {
            return await _context.Purchases
                .Include(p => p.Items)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }

        // Get purchase by ID
        public async Task<Purchase?> GetByIdAsync(int id)
        {
            return await _context.Purchases
                .Include(p => p.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);
        }

        // Get purchase for updating
        public async Task<Purchase?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Purchases
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PurchaseId == id);
        }

        // Supplier operations
        public async Task<Supplier?> GetSupplierByIdAsync(int supplierId)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == supplierId);
        }

        public async Task<bool> SupplierExistsAsync(int supplierId)
        {
            return await _context.Suppliers
                .AnyAsync(s => s.SupplierId == supplierId);
        }

        public async Task<decimal> GetSupplierOutstandingAsync(
            int supplierId)
        {
            return await _context.Purchases
                .Where(p => p.SupplierId == supplierId)
                .SumAsync(p =>
                    (decimal?)(p.TotalAmount - p.PaidAmount)) ?? 0;
        }

        // Product operations
        public async Task<Dictionary<int, Product>> GetProductsByIdsAsync(
            List<int> productIds)
        {
            return await _context.Product
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);
        }

        // Payment operations
        public async Task<decimal> GetRecordedPaymentsTotalAsync(
            int purchaseId)
        {
            return await _context.SupplierPayments
                .Where(p => p.PurchaseId == purchaseId)
                .SumAsync(p => (decimal?)p.AmountPaid) ?? 0;
        }

        public async Task<bool> HasPaymentsAsync(int purchaseId)
        {
            return await _context.SupplierPayments
                .AnyAsync(p => p.PurchaseId == purchaseId);
        }

        public async Task<List<SupplierPayment>> GetPaymentHistoryAsync(
            int purchaseId)
        {
            return await _context.SupplierPayments
                .Where(p => p.PurchaseId == purchaseId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task AddPaymentAsync(SupplierPayment payment)
        {
            await _context.SupplierPayments.AddAsync(payment);
        }

        // Purchase operations
        public async Task AddAsync(Purchase purchase)
        {
            await _context.Purchases.AddAsync(purchase);
        }

        public Task DeleteAsync(Purchase purchase)
        {
            _context.Purchases.Remove(purchase);
            return Task.CompletedTask;
        }

        public async Task<bool> PurchaseExistsAsync(int purchaseId)
        {
            return await _context.Purchases
                .AnyAsync(p => p.PurchaseId == purchaseId);
        }

        // Reports
        public async Task<List<Purchase>> GetPartialPurchasesAsync()
        {
            return await _context.Purchases
                .Include(p => p.Items)
                .Where(p => p.PaidAmount > 0 &&
                            p.PaidAmount < p.TotalAmount)
                .ToListAsync();
        }

        public async Task<List<Purchase>> GetOverduePurchasesAsync(
            DateTime today)
        {
            return await _context.Purchases
                .Include(p => p.Items)
                .Where(p => p.DueDate != null &&
                            p.DueDate < today &&
                            p.PaidAmount < p.TotalAmount)
                .ToListAsync();
        }
        public void RemovePurchaseItems(IEnumerable<PurchaseItem> items)
        {
            _context.PurchaseItems.RemoveRange(items);
        }
        // Save changes
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Database transaction
        public async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                await operation();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}

