using System.ComponentModel.DataAnnotations;

namespace ProfitGuard.Application.DTOs.Sales
{
    public class SaleUpdateDto
    {
        public DateTime SaleDate { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one product is required.")]
        public List<SaleItemUpdateDto> Items { get; set; } = new();
    }

    public class SaleItemUpdateDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal SellingPrice { get; set; }
    }
}