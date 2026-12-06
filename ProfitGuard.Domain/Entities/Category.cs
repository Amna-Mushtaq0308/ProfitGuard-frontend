
using System.ComponentModel.DataAnnotations;

namespace  ProfitGuard.Domain.Entities
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? BusinessOwnerId { get; set; }

        public ICollection<Product> Products { get; set; }
    = new List<Product>();
    }
}

