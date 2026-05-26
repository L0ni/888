using System.ComponentModel.DataAnnotations;

namespace _111.Models
{
    public class Product
    {
        [Key]
        public string Article { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? Supplier { get; set; }

        public string? Manufacturer { get; set; }

        public string? Category { get; set; }

        public int Discount { get; set; }

        public int QuantityInStock { get; set; }

        public string? Description { get; set; }

        public string? Photo { get; set; }
    }
}
