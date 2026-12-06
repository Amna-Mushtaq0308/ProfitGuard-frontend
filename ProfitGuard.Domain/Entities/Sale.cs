
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

    namespace ProfitGuard.Domain.Entities
    {
    [Table("Sale")]
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        // Old properties - kept for existing records
        [Required]
        public int ProductId { get; set; }

        public DateTime SaleDate { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal SellingPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // New property - supports multiple products
        public ICollection<SaleItem> Items { get; set; }
            = new List<SaleItem>();
        public bool StockDeducted { get; set; } = false;

        public string? BusinessOwnerId { get; set; }
    }
}
