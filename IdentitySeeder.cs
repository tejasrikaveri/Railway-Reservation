using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<Passenger>>();

            // 1) Ensure roles exist
            var roles = new[] { "Admin", "User" };
            foreach (var roleName in roles)
            {
                if (!await roleMgr.RoleExistsAsync(roleName))
                {
                    var result = await roleMgr.CreateAsync(new IdentityRole(roleName)
                    {
                        ConcurrencyStamp = Guid.NewGuid().ToString()
                    });
                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            $"Failed creating role '{roleName}': {string.Join("; ", result.Errors.Select(e => e.Description))}");
                }
            }

            // 2) Ensure default admin exists and is in Admin role
            const string adminEmail = "admin@railway.com";
            const string adminUserName = "admin";
            const string adminPassword = "Admin@123";

            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new Passenger
                {
                    Email = adminEmail,
                    UserName = adminUserName,
                    Name = "System Admin",
                    Age = 30,
                    EmailConfirmed = true
                };

                var createResult = await userMgr.CreateAsync(admin, adminPassword);
                if (!createResult.Succeeded)
                    throw new InvalidOperationException(
                        $"Failed creating admin user: {string.Join("; ", createResult.Errors.Select(e => e.Description))}");
            }

            if (!await userMgr.IsInRoleAsync(admin, "Admin"))
            {
                var addRoleResult = await userMgr.AddToRoleAsync(admin, "Admin");
                if (!addRoleResult.Succeeded)
                    throw new InvalidOperationException(
                        $"Failed assigning Admin role: {string.Join("; ", addRoleResult.Errors.Select(e => e.Description))}");
            }
        }
        public static async Task UseIdentitySeederAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            await SeedAsync(scope.ServiceProvider);
        }
    }
}