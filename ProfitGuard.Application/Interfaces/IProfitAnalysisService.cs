
using ProfitGuard.Application.DTOs.ProfitAnalysis;

namespace ProfitGuard.Application.Interfaces
{
    public interface IProfitAnalysisService
    {
        Task<ProfitSummaryDto> GetProfitSummaryAsync();

        Task<List<ProductProfitDto>> GetProductProfitAsync();

        Task<List<LowMarginProductDto>> GetLowMarginProductsAsync(
            decimal threshold);

        Task<object> GetDateWiseSummaryAsync(
            DateTime startDate,
            DateTime endDate);

        Task<object> GetMonthlySummaryAsync(int year);

        Task<object> GetProfitMarginChangesAsync(
            int year,
            decimal changeThreshold);
    }
}

