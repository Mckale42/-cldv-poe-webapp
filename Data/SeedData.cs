using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace WebApplication3.Data
{
    public static class SeedData
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            string[] roleNames = { "Admin", "Customer" };

            // 🔹 Ensure roles exist
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 🔹 Seed Admin user
            var adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // 🔹 Seed 1st Customer user
            var customerEmail1 = "customer@example.com";
            var customerUser1 = await userManager.FindByEmailAsync(customerEmail1);

            if (customerUser1 == null)
            {
                customerUser1 = new IdentityUser
                {
                    UserName = customerEmail1,
                    Email = customerEmail1,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(customerUser1, "Customer123!");
                await userManager.AddToRoleAsync(customerUser1, "Customer");
            }

            // 🔹 Seed 2nd Customer user
            var customerEmail2 = "customer2@example.com";
            var customerUser2 = await userManager.FindByEmailAsync(customerEmail2);

            if (customerUser2 == null)
            {
                customerUser2 = new IdentityUser
                {
                    UserName = customerEmail2,
                    Email = customerEmail2,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(customerUser2, "Customer123!");
                await userManager.AddToRoleAsync(customerUser2, "Customer");
            }
        }
    }
}