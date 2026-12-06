using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfitGuard.Domain.Entities
{
    [Table("Expense")]
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }

        [Required]
        [StringLength(100)]
        public string ExpenseTitle { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ExpenseCategory { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime ExpenseDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        public string? BusinessOwnerId { get; set; }
    }
}

