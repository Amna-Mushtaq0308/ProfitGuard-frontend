
namespace ProfitGuard.Application.DTOs.LeakageDetection
{
    public class LeakageSalesData
    {
        public int SaleId { get; set; }

        public DateTime SaleDate { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal SellingPrice { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal TotalCost { get; set; }

        public decimal Profit { get; set; }
    }
}
