
using ProfitGuard.Application.DTOs.LeakageDetection;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface ILeakageDetectionRepository
    {
        Task<List<LeakageSalesData>> GetSalesDataAsync(
            DateTime? startDate = null,
            DateTime? endDate = null);

        Task<List<Expense>> GetExpensesAsync(
            DateTime? startDate = null,
            DateTime? endDate = null);

        Task<Product?> GetProductByIdAsync(int productId);

        Task<List<Purchase>> GetOverduePurchasesAsync(DateTime today);
    }
}
