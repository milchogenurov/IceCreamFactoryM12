using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace IceCreamFactoryM12.Models
{
    public class ApplicationUser:IdentityUser
    {
        [Required]
        [MinLength(4)]
        public string FirstName { get; set; }
        [Required]
        [MinLength(4)]
        public string LastName { get; set; }
    }
}
