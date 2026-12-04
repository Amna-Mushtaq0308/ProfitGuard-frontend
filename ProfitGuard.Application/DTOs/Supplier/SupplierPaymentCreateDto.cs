namespace ProfitGuard.Application.DTOs.Supplier
{
    public class SupplierPaymentCreateDto
    {
        public decimal AmountPaid { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? PaymentMethod { get; set; }

        public string? Notes { get; set; }
    }
}
