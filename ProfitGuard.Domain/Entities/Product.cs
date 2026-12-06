namespace ProfitGuard.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public decimal PurchasePrice { get; set; }

        public decimal SellingPrice { get; set; }

        public int StockQuantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public int OpeningStock { get; set; }

        public string? BusinessOwnerId { get; set; }
    }
}

