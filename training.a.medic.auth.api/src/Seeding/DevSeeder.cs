using Microsoft.AspNetCore.Identity;
using Training.A.Medic.Auth.Api.Models;

namespace Training.A.Medic.Auth.Api.Seeding;

public static class DevSeeder
{
    private static readonly (string Email, string Password, string Role, string FullName)[] DevAccounts =
    [
        ("superadmin@local.dev", "SuperAdmin123!", "SuperAdmin", "Dev Super Admin"),
        ("admin@local.dev",      "Admin123!",      "Admin",      "Dev Admin"),
        ("student@local.dev",    "Student123!",    "Student",    "Dev Student"),
        ("user@local.dev",       "User123!",       "User",       "Dev User")
    ];

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var env = services.GetRequiredService<IHostEnvironment>();
        if (!env.IsDevelopment())
            return;

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var roleName in new[] { "SuperAdmin", "Admin", "Student", "User" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var (email, password, role, fullName) in DevAccounts)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing is not null)
                continue;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                Status = "Active"
            };

            var create = await userManager.CreateAsync(user, password);
            if (!create.Succeeded)
                throw new InvalidOperationException($"Failed to seed {email}: {string.Join(", ", create.Errors.Select(e => e.Description))}");

            await userManager.AddToRoleAsync(user, role);
        }
    }
}
