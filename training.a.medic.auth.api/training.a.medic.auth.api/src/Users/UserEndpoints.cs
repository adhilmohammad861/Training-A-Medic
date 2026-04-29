using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Training.A.Medic.Auth.Api.Data;
using Training.A.Medic.Auth.Api.Models;

namespace Training.A.Medic.Auth.Api.Users;

public static class UserEndpoints
{
    private static readonly HashSet<string> AllowedRoles =
        new(StringComparer.OrdinalIgnoreCase) { "SuperAdmin", "Admin", "Student" };

    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/users")
            .WithTags("Users")
            .RequireAuthorization(policy => policy.RequireRole("SuperAdmin"));

        // POST /users
        group.MapPost(
            "/",
            async Task<IResult> (
                [FromBody] CreateUserRequest body,
                UserManager<ApplicationUser> userManager,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(body.FullName) ||
                    string.IsNullOrWhiteSpace(body.Email) ||
                    string.IsNullOrWhiteSpace(body.Password) ||
                    string.IsNullOrWhiteSpace(body.Role))
                    return Results.BadRequest(new { message = "All fields are required." });

                if (!AllowedRoles.Contains(body.Role))
                    return Results.BadRequest(new { message = $"Role must be one of: {string.Join(", ", AllowedRoles)}." });

                var existing = await userManager.FindByEmailAsync(body.Email);
                if (existing is not null)
                    return Results.Conflict(new { message = "A user with that email already exists." });

                var user = new ApplicationUser
                {
                    UserName = body.Email,
                    Email = body.Email,
                    EmailConfirmed = true,
                    FullName = body.FullName,
                    Status = "Active"
                };

                var createResult = await userManager.CreateAsync(user, body.Password);
                if (!createResult.Succeeded)
                    return Results.BadRequest(new { message = string.Join("; ", createResult.Errors.Select(e => e.Description)) });

                await userManager.AddToRoleAsync(user, body.Role);

                var response = new UserResponse(user.Id, user.FullName, user.Email!, [body.Role], user.Status);
                return Results.Created($"/users/{user.Id}", response);
            });

        // GET /users?page=1&pageSize=10&search=
        group.MapGet(
            "/",
            async Task<IResult> (
                AppDbContext db,
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] string? search = null) =>
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var query = db.Users.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim().ToLower();
                    query = query.Where(u =>
                        (u.Email != null && u.Email.ToLower().Contains(term)) ||
                        (u.FullName != null && u.FullName.ToLower().Contains(term)));
                }

                var totalCount = await query.CountAsync();

                var users = await query
                    .OrderBy(u => u.Email)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new { u.Id, u.FullName, u.Email, u.Status })
                    .ToListAsync();

                // Bulk-load roles for returned users to avoid N+1
                var userIds = users.Select(u => u.Id).ToList();
                var roleMap = await (
                    from ur in db.UserRoles
                    join r in db.Roles on ur.RoleId equals r.Id
                    where userIds.Contains(ur.UserId)
                    select new { ur.UserId, r.Name }
                ).ToListAsync();

                var roleLookup = roleMap
                    .GroupBy(x => x.UserId)
                    .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.Select(x => x.Name!).ToList());

                var items = users.Select(u => new UserResponse(
                    u.Id,
                    u.FullName,
                    u.Email ?? string.Empty,
                    roleLookup.TryGetValue(u.Id, out var roles) ? roles : [],
                    u.Status
                )).ToList();

                return Results.Ok(new UsersListResponse(items, totalCount, page, pageSize));
            });

        // PUT /users/{id}
        group.MapPut(
            "/{id}",
            async Task<IResult> (
                string id,
                [FromBody] UpdateUserRequest body,
                UserManager<ApplicationUser> userManager) =>
            {
                var user = await userManager.FindByIdAsync(id);
                if (user is null)
                    return Results.NotFound(new { message = "User not found." });

                if (body.Role is not null && !AllowedRoles.Contains(body.Role))
                    return Results.BadRequest(new { message = $"Role must be one of: {string.Join(", ", AllowedRoles)}." });

                if (!string.IsNullOrWhiteSpace(body.FullName))
                    user.FullName = body.FullName;

                if (!string.IsNullOrWhiteSpace(body.Email) &&
                    !string.Equals(user.Email, body.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var emailInUse = await userManager.FindByEmailAsync(body.Email);
                    if (emailInUse is not null)
                        return Results.Conflict(new { message = "A user with that email already exists." });

                    await userManager.SetEmailAsync(user, body.Email);
                    await userManager.SetUserNameAsync(user, body.Email);
                }
                else
                {
                    await userManager.UpdateAsync(user);
                }

                if (body.Role is not null)
                {
                    var currentRoles = await userManager.GetRolesAsync(user);
                    if (currentRoles.Count > 0)
                        await userManager.RemoveFromRolesAsync(user, currentRoles);
                    await userManager.AddToRoleAsync(user, body.Role);
                }

                var updatedRoles = (await userManager.GetRolesAsync(user)).ToList();
                return Results.Ok(new UserResponse(user.Id, user.FullName, user.Email ?? string.Empty, updatedRoles, user.Status));
            });

        // DELETE /users/{id}  →  soft deactivate
        group.MapDelete(
            "/{id}",
            async Task<IResult> (
                string id,
                UserManager<ApplicationUser> userManager) =>
            {
                var user = await userManager.FindByIdAsync(id);
                if (user is null)
                    return Results.NotFound(new { message = "User not found." });

                user.Status = "Inactive";
                await userManager.UpdateAsync(user);

                return Results.NoContent();
            });

        return app;
    }
}
