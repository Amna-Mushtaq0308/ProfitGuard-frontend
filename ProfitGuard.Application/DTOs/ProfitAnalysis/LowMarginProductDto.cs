namespace ProfitGuard.Application.DTOs.ProfitAnalysis
{
    public class LowMarginProductDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }= string.Empty;

        public decimal SellingPrice { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal ProfitMargin { get; set; }
    }
}
