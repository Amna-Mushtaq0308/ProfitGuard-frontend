namespace ProfitGuard.Application.DTOs.Product
{
    public class ProductResponseDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }

        public decimal SellingPrice { get; set; }

        public int StockQuantity { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? CategoryId { get; set; }

        public string? CategoryName { get; set; }
    }
}

