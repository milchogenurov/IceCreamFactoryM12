using IceCreamFactoryM12.Models;
using Microsoft.AspNetCore.Identity;

namespace IceCreamFactoryM12.Roles
{
    public class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // ROLES
            string[] roles = { "Owner", "Worker", "Client" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // OWNER USER
            string ownerEmail = "dimitarivanov@yahoo.com";
            string ownerPassword = "123456";

            var owner = await userManager.FindByEmailAsync(ownerEmail);

            if (owner == null)
            {
                owner = new ApplicationUser
                {
                    UserName = ownerEmail, // 🔥 ВАЖНО: username = email
                    Email = ownerEmail,
                    EmailConfirmed = true,
                    FirstName = "Dimitar",
                    LastName = "Ivanov"
                };

                var result = await userManager.CreateAsync(owner, ownerPassword);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "Failed to create owner user: " +
                        string.Join(", ", result.Errors.Select(e => e.Description))
                    );
                }

                await userManager.AddToRoleAsync(owner, "Owner");
            }
        }
    }
}
