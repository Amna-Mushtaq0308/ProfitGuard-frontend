namespace ProfitGuard.Application.DTOs.Supplier
{
    public class SupplierResponseDto
    {
        public int SupplierId { get; set; }

        public string SupplierName { get; set; }= string.Empty;

        public string? ContactPerson { get; set; }

        public string ContactNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}

