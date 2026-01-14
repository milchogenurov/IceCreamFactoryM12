using System.ComponentModel.DataAnnotations;

namespace IceCreamFactoryM12.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        // One category → many products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
