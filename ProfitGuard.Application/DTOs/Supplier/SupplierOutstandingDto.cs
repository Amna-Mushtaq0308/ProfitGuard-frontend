namespace ProfitGuard.Application.DTOs.Supplier
{
    public class SupplierOutstandingDto
    {
        public int PurchaseId { get; set; }

        public int SupplierId { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal OutstandingAmount { get; set; }

        public DateTime DueDate { get; set; }

        public int DaysOverdue { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;
    }
}

