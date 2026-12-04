namespace ProfitGuard.Application.DTOs.Expenses
{
    public class ExpenseResponseDto
    {
        public int ExpenseId { get; set; }

        public string ExpenseTitle { get; set; }= string.Empty;

        public string ExpenseCategory { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime ExpenseDate { get; set; }

        public decimal Amount { get; set; }

        public string? PaymentMethod { get; set; }
    }
}
