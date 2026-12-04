
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfitGuard.Domain.Entities
{
    public class SupplierPayment
    {
        [Key]
        public int SupplierPaymentId { get; set; }

        public int PurchaseId { get; set; }

        [ForeignKey("PurchaseId")]
        public Purchase? Purchase { get; set; }

        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string? PaymentMethod { get; set; }

        public string? Notes { get; set; }
    }
}
