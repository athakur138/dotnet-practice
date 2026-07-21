using Ecommerce_DBFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_DBFirst.Services
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(EcommerceDbFirstContext context)
        {
            if (!await context.Roles.AnyAsync())
            {
                context.Roles.AddRange(
                    new Role { RoleName = "Admin" },
                    new Role { RoleName = "User" });
                await context.SaveChangesAsync();
            }

            if (!await context.Users.AnyAsync(u => u.Username == "admin"))
            {
                var adminRole = await context.Roles.FirstAsync(r => r.RoleName == "Admin");
                var (saltBase64, hashBase64) = PasswordHasher.CreateHash("test@123");

                context.Users.Add(new User
                {
                    Username = "admin",
                    DisplayName = "Application Admin",
                    RoleId = adminRole.RoleId,
                    SaltBase64 = saltBase64,
                    PasswordHashBase64 = hashBase64,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
