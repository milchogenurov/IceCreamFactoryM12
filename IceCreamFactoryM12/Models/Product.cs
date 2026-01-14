using System.ComponentModel.DataAnnotations;

namespace IceCreamFactoryM12.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Flavour { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Portion { get; set; } = null!;

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, 1000)]
        public decimal Price { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        // ✅ NEW: Description
        [MaxLength(500)]
        public string? Description { get; set; }

        // 🔑 Category relation
        [Required]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

    }
}
 