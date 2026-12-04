namespace ProfitGuard.Application.DTOs.Purchase
{
    public class PurchaseResponseDto
    {
        public int PurchaseId { get; set; }

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public DateTime PurchaseDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal OutstandingAmount { get; set; }

        public DateTime? DueDate { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;

        public List<PurchaseItemResponseDto> Items { get; set; } = new();
    }

    public class PurchaseItemResponseDto
    {
        public int PurchaseItemId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
