using System.ComponentModel.DataAnnotations;

namespace ProfitGuard.Application.DTOs.Category
{
    public class CategoryCreatedto
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
