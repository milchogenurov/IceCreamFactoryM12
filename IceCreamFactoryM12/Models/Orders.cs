using System.ComponentModel.DataAnnotations;

namespace IceCreamFactoryM12.Models
{
    public class Orders
    {
        [Key]
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Status { get; set; }
        public int TotalPrice { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
