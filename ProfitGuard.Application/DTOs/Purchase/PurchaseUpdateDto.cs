using System.ComponentModel.DataAnnotations;

namespace ProfitGuard.Application.DTOs.Purchase
{
    public class PurchaseUpdateDto
    {
        [Required]
        public int SupplierId { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        public DateTime? DueDate { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one product is required.")]
        public List<PurchaseItemUpdateDto> Items { get; set; } = new();

    }

    public class PurchaseItemUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PurchasePrice { get; set; }
    }
}
