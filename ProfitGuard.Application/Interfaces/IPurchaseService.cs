
using ProfitGuard.Application.DTOs.Purchase;
using ProfitGuard.Application.DTOs.Supplier;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface IPurchaseService
    {
        // Get purchases
        Task<List<Purchase>> GetPurchasesAsync();

        Task<Purchase?> GetPurchaseByIdAsync(int id);

        // Create and update
        Task<Purchase> CreatePurchaseAsync(PurchaseCreateDto dto);

        Task<Purchase?> UpdatePurchaseAsync(
            int id, PurchaseUpdateDto dto);

        // Delete
        Task<bool> DeletePurchaseAsync(int id);

        // Purchase reports
        Task<List<Purchase>> GetPartialPurchasesAsync();

        Task<List<Purchase>> GetOverduePurchasesAsync();

        // Supplier outstanding
        Task<(Supplier Supplier, decimal TotalOutstanding)?>
            GetSupplierOutstandingAsync(int supplierId);

        // Supplier payments
        Task<SupplierPayment?> MakePaymentAsync(
            int purchaseId, SupplierPaymentCreateDto dto);

        Task<List<SupplierPayment>?> GetPaymentHistoryAsync(
            int purchaseId);
        Task<Supplier?> GetSupplierByIdAsync(int supplierId);
    }
}
