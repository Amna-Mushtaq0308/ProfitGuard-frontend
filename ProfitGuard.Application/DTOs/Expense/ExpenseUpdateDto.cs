using System.ComponentModel.DataAnnotations;

namespace ProfitGuard.Application.DTOs.Expenses
{
    public class ExpenseUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string ExpenseTitle { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ExpenseCategory { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime ExpenseDate { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public string? PaymentMethod { get; set; }
    }
}
    
