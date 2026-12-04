namespace ProfitGuard.Application.DTOs.Product
{
        public class ProductUpdateDto
        {
            public string ProductName { get; set; } = string.Empty;

            public string SKU { get; set; } = string.Empty;

            public decimal PurchasePrice { get; set; }

            public decimal SellingPrice { get; set; }

            public int StockQuantity { get; set; }
        public int? CategoryId { get; set; }
        }
    }
