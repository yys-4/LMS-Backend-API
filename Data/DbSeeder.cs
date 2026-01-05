using LmsBackend.Models;
using Microsoft.AspNetCore.Identity;

namespace LmsBackend.Data;

/// <summary>
/// Seeds required data on application startup.
/// </summary>
public static class DbSeeder
{
    /// <summary>
    /// Creates the RBAC roles if they don't exist.
    /// </summary>
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Core roles for the LMS permission model
        string[] roles = { "Admin", "Instructor", "Student" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                Console.WriteLine($"[Seed] Created role: {role}");
            }
        }
    }

    /// <summary>
    /// Creates a default admin for initial system access.
    /// NOTE: Disable in production - use proper user provisioning.
    /// </summary>
    public static async Task SeedDefaultAdminAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        const string adminEmail = "admin@lms.com";
        const string adminPassword = "Admin@123!";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        
        if (adminUser == null)
        {
            adminUser = new User
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine($"[Seed] Created default admin: {adminEmail}");
            }
        }
    }
}
