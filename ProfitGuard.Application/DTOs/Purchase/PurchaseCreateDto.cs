using System.ComponentModel.DataAnnotations;

namespace ProfitGuard.Application.DTOs.Purchase
{
    public class PurchaseCreateDto
    {
        [Required]
        public int SupplierId { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        public DateTime? DueDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PaidAmount { get; set; } = 0;

        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<PurchaseItemCreateDto> Items { get; set; } = new();
    }

    public class PurchaseItemCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PurchasePrice { get; set; }
    }
}
