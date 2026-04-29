using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Training.A.Medic.Auth.Api.Data;
using Training.A.Medic.Auth.Api.Models;

namespace Training.A.Medic.Auth.Api.Seeding;

public static class DevSeeder
{
    private static readonly (string Email, string Password, string Role, string FullName)[] DevAccounts =
    [
        ("superadmin@local.dev", "SuperAdmin123!", "SuperAdmin", "Dev Super Admin"),
        ("admin@local.dev", "Admin123!", "Admin", "Dev Admin"),
        ("student@local.dev", "Student123!", "Student", "Dev Student"),
        ("user@local.dev", "User123!", "User", "Dev User")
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

        await SeedBatchesAsync(services, userManager, ct);
    }

    private static async Task SeedBatchesAsync(
        IServiceProvider services,
        UserManager<ApplicationUser> userManager,
        CancellationToken ct)
    {
        var db = services.GetRequiredService<AppDbContext>();

        if (await db.Batches.AnyAsync(ct))
            return;

        var batchAlpha = new Batch { Name = "Batch Alpha", TrainingCenterId = "TC-001" };
        var batchBeta = new Batch { Name = "Batch Beta", TrainingCenterId = "TC-001" };

        db.Batches.AddRange(batchAlpha, batchBeta);
        await db.SaveChangesAsync(ct);

        // Assign the dev student to Batch Alpha
        var student = await userManager.FindByEmailAsync("student@local.dev");
        if (student is not null)
        {
            var alreadyAssigned = await db.BatchStudents
                .AnyAsync(bs => bs.StudentId == student.Id, ct);

            if (!alreadyAssigned)
            {
                db.BatchStudents.Add(new BatchStudent
                {
                    BatchId = batchAlpha.Id,
                    StudentId = student.Id
                });
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
