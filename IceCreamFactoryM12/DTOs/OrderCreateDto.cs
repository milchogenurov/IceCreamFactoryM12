using System.ComponentModel.DataAnnotations;

namespace IceCreamFactoryM12.DTOs
{
    public class OrderCreateDto
    {
        [Required]
        public string InvoiceName { get; set; }

        [Required]
        public string InvoiceAddress { get; set; }

        [Required, EmailAddress]
        public string InvoiceEmail { get; set; }

        [Required]
        public string InvoicePhone { get; set; }

        public string? EIK { get; set; }

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
