
using ProfitGuard.Application.DTOs.ProfitAnalysis;
using ProfitGuard.Domain.Entities;

namespace ProfitGuard.Application.Interfaces
{
    public interface IProfitAnalysisRepository
    {
        Task<decimal> GetTotalRevenueAsync(
            DateTime? startDate = null,
            DateTime? endDate = null);

        Task<List<SalesProfitData>> GetSalesDataAsync(
            DateTime? startDate = null,
            DateTime? endDate = null);

        Task<List<ExpenseProfitData>> GetExpenseDataAsync(
            DateTime? startDate = null,
            DateTime? endDate = null);

        Task<List<Product>> GetAllProductsAsync();
    }
}
