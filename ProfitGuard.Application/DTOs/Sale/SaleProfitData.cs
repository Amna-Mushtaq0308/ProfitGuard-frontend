namespace ProfitGuard.Application.DTOs.ProfitAnalysis
{
    public class SalesProfitData
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Revenue { get; set; }

        public decimal Cost { get; set; }

        public int Month { get; set; }
    }
}