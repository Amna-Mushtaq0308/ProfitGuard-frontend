
using ProfitGuard.Application.DTOs.LeakageDetection;

namespace ProfitGuard.Application.Interfaces
{
    public interface ILeakageDetectionService
    {
        Task<object> GetBelowCostSalesAsync();

        Task<object> GetDuplicateExpensesAsync();

        Task<object?> GetInventoryDiscrepancyAsync(
            InventoryCheckDto dto);

        Task<object> GetOverdueSupplierPaymentsAsync();

        Task<object> GetHighExpensesAsync(decimal minimumAmount);

        Task<object> GetUnifiedReportAsync(
            int? year,
            decimal minimumExpenseAmount);
    }
}
