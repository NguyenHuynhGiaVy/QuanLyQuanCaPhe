using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Identity;

namespace CoffeeShopManagement.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<ApplicationUser>>();

            //------------------------------------------------
            // Seed Roles
            //------------------------------------------------

            string[] roles =
            {
                "Admin",
                "Manager",
                "Cashier",
                "Barista",
                "Customer"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            //------------------------------------------------
            // Seed Admin
            //------------------------------------------------

            string adminEmail = "admin@coffee.com";

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    FullName = "System Administrator",

                    UserName = adminEmail,

                    Email = adminEmail,

                    EmailConfirmed = true,

                    PhoneNumber = "0900000000",

                    Address = "Ho Chi Minh City",

                    IsActive = true,

                    CreatedDate = DateTime.Now
                };

                var result = await userManager.CreateAsync(
                    admin,
                    "Admin@123"
                );

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}