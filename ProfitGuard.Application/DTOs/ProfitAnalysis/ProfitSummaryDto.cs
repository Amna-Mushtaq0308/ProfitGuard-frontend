namespace ProfitGuard.Application.DTOs.ProfitAnalysis
{
    public class ProfitSummaryDto
    {
        public decimal TotalSalesRevenue { get; set; }

        public decimal CostOfGoodsSold { get; set; }

        public decimal GrossProfit { get; set; }

        public decimal TotalOperationalExpenses { get; set; }

        public decimal NetProfit { get; set; }

        public decimal GrossProfitMargin { get; set; }

        public decimal NetProfitMargin { get; set; }
    }
}
