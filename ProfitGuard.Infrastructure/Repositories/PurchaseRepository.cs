
using Microsoft.EntityFrameworkCore;
using ProfitGuard.Application.Interfaces;
using ProfitGuard.Domain.Entities;
using ProfitGuard.Infrastructure.Data;

namespace ProfitGuard.Infrastructure.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public PurchaseRepository(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        // Get all purchases belonging to the logged-in owner
        public async Task<List<Purchase>> GetAllAsync()
        {
            return await _context.Purchases
                .Where(p => p.BusinessOwnerId == _currentUser.UserId)
                .Include(p => p.Items)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }

        // Get purchase by ID
        public async Task<Purchase?> GetByIdAsync(int id)
        {
            return await _context.Purchases
                .Where(p =>
                    p.PurchaseId == id &&
                    p.BusinessOwnerId == _currentUser.UserId)
                .Include(p => p.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync();
        }

        // Get purchase for updating
        public async Task<Purchase?> GetByIdForUpdateAsync(int id)
        {
            return await _context.Purchases
                .Where(p =>
                    p.PurchaseId == id &&
                    p.BusinessOwnerId == _currentUser.UserId)
                .Include(p => p.Items)
                .FirstOrDefaultAsync();
        }

        // Supplier operations
        public async Task<Supplier?> GetSupplierByIdAsync(int supplierId)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.SupplierId == supplierId &&
                    s.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<bool> SupplierExistsAsync(int supplierId)
        {
            return await _context.Suppliers
                .AnyAsync(s =>
                    s.SupplierId == supplierId &&
                    s.BusinessOwnerId == _currentUser.UserId);
        }

        public async Task<decimal> GetSupplierOutstandingAsync(
            int supplierId)
        {
            return await _context.Purchases
                .Where(p =>
                    p.SupplierId == supplierId &&
                    p.BusinessOwnerId == _currentUser.UserId)
                .SumAsync(p =>
                    (decimal?)(p.TotalAmount - p.PaidAmount)) ?? 0;
        }

        // Product operations
        public async Task<Dictionary<int, Product>> GetProductsByIdsAsync(
            List<int> productIds)
        {
            return await _context.Product
                .Where(p =>
                    productIds.Contains(p.ProductId) &&
                    p.BusinessOwnerId == _currentUser.UserId)
                .ToDictionaryAsync(p => p.ProductId);
        }

        // Payment operations
        public async Task<decimal> GetRecordedPaymentsTotalAsync(
            int purchaseId)
        {
            return await _context.SupplierPayments
                .Where(payment =>
                    payment.PurchaseId == purchaseId &&
                    _context.Purchases.Any(p =>
                        p.PurchaseId == payment.PurchaseId &&
                        p.BusinessOwnerId == _currentUser.UserId))
                .SumAsync(p => (decimal?)p.AmountPaid) ?? 0;
        }

        public async Task<bool> HasPaymentsAsync(int purchaseId)
        {
            return await _context.SupplierPayments
                .AnyAsync(payment =>
                    payment.PurchaseId == purchaseId &&
                    _context.Purchases.Any(p =>
                        p.PurchaseId == payment.PurchaseId &&
                        p.BusinessOwnerId == _currentUser.UserId));
        }

        public async Task<List<SupplierPayment>> GetPaymentHistoryAsync(
            int purchaseId)
        {
            return await _context.SupplierPayments
                .Where(payment =>
                    payment.PurchaseId == purchaseId &&
                    _context.Purchases.Any(p =>
                        p.PurchaseId == payment.PurchaseId &&
                        p.BusinessOwnerId == _currentUser.UserId))
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task AddPaymentAsync(SupplierPayment payment)
        {
            bool ownsPurchase = await _context.Purchases
                .AnyAsync(p =>
                    p.PurchaseId == payment.PurchaseId &&
                    p.BusinessOwnerId == _currentUser.UserId);

            if (!ownsPurchase)
                throw new KeyNotFoundException("Purchase not found.");

            await _context.SupplierPayments.AddAsync(payment);
        }

        // Purchase operations
        public async Task AddAsync(Purchase purchase)
        {
            bool ownsSupplier = await _context.Suppliers
                .AnyAsync(s =>
                    s.SupplierId == purchase.SupplierId &&
                    s.BusinessOwnerId == _currentUser.UserId);

            if (!ownsSupplier)
                throw new KeyNotFoundException("Supplier not found.");

            purchase.BusinessOwnerId = _currentUser.UserId;

            await _context.Purchases.AddAsync(purchase);
        }

        public async Task DeleteAsync(Purchase purchase)
        {
            var existingPurchase = await _context.Purchases
                .FirstOrDefaultAsync(p =>
                    p.PurchaseId == purchase.PurchaseId &&
                    p.BusinessOwnerId == _currentUser.UserId);

            if (existingPurchase == null)
                throw new KeyNotFoundException("Purchase not found.");

            _context.Purchases.Remove(existingPurchase);
        }

        public async Task<bool> PurchaseExistsAsync(int purchaseId)
        {
            return await _context.Purchases
                .AnyAsync(p =>
                    p.PurchaseId == purchaseId &&
                    p.BusinessOwnerId == _currentUser.UserId);
        }

        // Reports
        public async Task<List<Purchase>> GetPartialPurchasesAsync()
        {
            return await _context.Purchases
                .Where(p =>
                    p.BusinessOwnerId == _currentUser.UserId &&
                    p.PaidAmount > 0 &&
                    p.PaidAmount < p.TotalAmount)
                .Include(p => p.Items)
                .ToListAsync();
        }

        public async Task<List<Purchase>> GetOverduePurchasesAsync(
            DateTime today)
        {
            return await _context.Purchases
                .Where(p =>
                    p.BusinessOwnerId == _currentUser.UserId &&
                    p.DueDate != null &&
                    p.DueDate < today &&
                    p.PaidAmount < p.TotalAmount)
                .Include(p => p.Items)
                .ToListAsync();
        }

        public void RemovePurchaseItems(IEnumerable<PurchaseItem> items)
        {
            // Call this only with items belonging to an owner-scoped purchase.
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
