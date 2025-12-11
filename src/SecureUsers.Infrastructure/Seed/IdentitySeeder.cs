using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecureUsers.Domain.Entities;

namespace SecureUsers.Infrastructure.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        var roles = new[] { "Admin", "Usuario", "Coder", "Comprador" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Admin por defecto para pruebas
        var adminEmail = "admin@demo.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                Email = adminEmail,
                UserName = adminEmail,
                Name = "Admin Demo",
                Status = UserStatus.Active,
                EmailConfirmed = true
            };

            var created = await userManager.CreateAsync(admin, "Admin123*");
            if (created.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
        else
        {
            var adminRoles = await userManager.GetRolesAsync(admin);
            if (!adminRoles.Contains("Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
