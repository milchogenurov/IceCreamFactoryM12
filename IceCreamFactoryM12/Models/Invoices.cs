using System.ComponentModel.DataAnnotations;

namespace IceCreamFactoryM12.Models
{
    
    public class Invoices
    {
        [Key]
        public string InvoiceName { get; set; }
        public string InvoicAddress { get; set; }
        public string InvoiceEmail { get; set; }
        public int InvoicePhone { get; set; }
        public string EIK { get; set; }
    }
}
