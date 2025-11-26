using Microsoft.AspNetCore.Identity;
using paymentManager.Models;

namespace paymentManager.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            // Application roles
            var roles = new List<string>
            {
                "full-admin",
                "transport-administrator",
                "floor-manager",
                "public-user",
                "ledger-management"
            };

            // Create roles if not exists
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Default password for all seeded users
            string defaultPassword = "User@123";

            // Sample users per role
            var sampleUsers = new List<(string Email, string Role, string FirstName, string LastName)>
            {
                ("fulladmin@test.com", "full-admin", "Full", "Admin"),
                ("transport@test.com", "transport-administrator", "Transport", "Admin"),
                ("floor@test.com", "floor-manager", "Floor", "Manager"),
                ("public@test.com", "public-user", "Public", "User"),
                ("ledger@test.com", "ledger-management", "Ledger", "Manager")
            };

            // Create users and assign roles
            foreach (var (Email, Role, FirstName, LastName) in sampleUsers)
            {
                if (await userManager.FindByEmailAsync(Email) == null)
                {
                    var user = new AppUser
                    {
                        UserName = Email,
                        Email = Email,
                        firstName = FirstName,
                        lastName = LastName,
                        MobileNo = "0710000000",
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, defaultPassword);

                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(user, Role);
                }
            }
        }
    }
}
