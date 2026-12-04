
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface IPurchaseRepository
    {
        // Get purchases
        Task<List<Purchase>> GetAllAsync();

        Task<Purchase?> GetByIdAsync(int id);

        Task<Purchase?> GetByIdForUpdateAsync(int id);

        // Supplier operations
        Task<Supplier?> GetSupplierByIdAsync(int supplierId);

        Task<bool> SupplierExistsAsync(int supplierId);

        Task<decimal> GetSupplierOutstandingAsync(int supplierId);

        // Product operations
        Task<Dictionary<int, Product>> GetProductsByIdsAsync(
            List<int> productIds);

        // Payment operations
        Task<decimal> GetRecordedPaymentsTotalAsync(int purchaseId);

        Task<bool> HasPaymentsAsync(int purchaseId);

        Task<List<SupplierPayment>> GetPaymentHistoryAsync(
            int purchaseId);

        Task AddPaymentAsync(SupplierPayment payment);

        // Purchase operations
        Task AddAsync(Purchase purchase);

        Task DeleteAsync(Purchase purchase);

        Task<bool> PurchaseExistsAsync(int purchaseId);

        // Reports
        Task<List<Purchase>> GetPartialPurchasesAsync();

        Task<List<Purchase>> GetOverduePurchasesAsync(DateTime today);
        void RemovePurchaseItems(IEnumerable<PurchaseItem> items);

        // Database operations
        Task SaveChangesAsync();

        Task ExecuteInTransactionAsync(Func<Task> operation);
    }
}
