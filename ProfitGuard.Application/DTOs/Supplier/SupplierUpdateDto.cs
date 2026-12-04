using System.ComponentModel.DataAnnotations;

namespace ProfitGuard.Application.DTOs.Supplier
{
    public class SupplierUpdatedto
    {
        [Required]
        public string SupplierName { get; set; } = string.Empty;

        public string? ContactPerson { get; set; }

        [Required]
        public string ContactNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}

