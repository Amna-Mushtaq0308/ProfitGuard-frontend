namespace ProfitGuard.Application.DTOs.ProfitAnalysis
{
    public class ProductProfitDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int QuantitySold { get; set; }

        public decimal TotalRevenue { get; set; }

        public decimal TotalCost { get; set; }

        public decimal GrossProfit { get; set; }

        public decimal ProfitMargin { get; set; }
    }
}
