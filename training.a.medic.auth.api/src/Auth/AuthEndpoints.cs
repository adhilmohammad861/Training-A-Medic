using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Training.A.Medic.Auth.Api.Data;
using Training.A.Medic.Auth.Api.Models;
using Training.A.Medic.Auth.Api.Options;
using Training.A.Medic.Auth.Api.Services;

namespace Training.A.Medic.Auth.Api.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost(
                "/login",
                async Task<IResult> (
                    [FromBody] LoginRequest body,
                    UserManager<ApplicationUser> users,
                    SignInManager<ApplicationUser> signIn,
                    IAccessTokenFactory accessTokens,
                    IRefreshTokenService refreshTokens,
                    IOptions<RefreshTokenOptions> refreshOpts,
                    HttpContext http,
                    IHostEnvironment env,
                    CancellationToken ct) =>
                {
                    var user = await users.FindByEmailAsync(body.Email);
                    if (user is null || !string.Equals(user.Status, "Active", StringComparison.OrdinalIgnoreCase))
                        return Results.Json(new { message = "Invalid email or password." }, statusCode: StatusCodes.Status401Unauthorized);

                    var check = await signIn.CheckPasswordSignInAsync(user, body.Password, lockoutOnFailure: true);
                    if (!check.Succeeded)
                        return Results.Json(new { message = "Invalid email or password." }, statusCode: StatusCodes.Status401Unauthorized);

                    var roles = (await users.GetRolesAsync(user)).ToList();
                    var (access, expiresIn) = accessTokens.Create(user, roles);

                    var refreshLifetime = TimeSpan.FromDays(refreshOpts.Value.LifetimeDays);
                    var (_, plainRefresh) = await refreshTokens.IssueAsync(
                        user.Id,
                        DateTime.UtcNow.Add(refreshLifetime),
                        ct);

                    AppendRefreshCookie(http, plainRefresh, refreshLifetime, env);

                    return Results.Ok(new LoginResponse(access, expiresIn, user.Id, user.Email ?? string.Empty, roles));
                })
            .AllowAnonymous();

        group.MapPost(
                "/refresh",
                async Task<IResult> (
                    UserManager<ApplicationUser> users,
                    IAccessTokenFactory accessTokens,
                    IRefreshTokenService refreshTokens,
                    IOptions<RefreshTokenOptions> refreshOpts,
                    HttpContext http,
                    IHostEnvironment env,
                    CancellationToken ct) =>
                {
                    if (!http.Request.Cookies.TryGetValue(AuthConstants.RefreshTokenCookieName, out var plain) ||
                        string.IsNullOrWhiteSpace(plain))
                        return Results.Json(new { message = "Missing refresh token." }, statusCode: StatusCodes.Status401Unauthorized);

                    var existing = await refreshTokens.FindActiveAsync(plain, ct);
                    if (existing is null)
                        return Results.Json(new { message = "Invalid or expired refresh token." }, statusCode: StatusCodes.Status401Unauthorized);

                    await refreshTokens.RevokeAsync(existing, ct);

                    var roles = (await users.GetRolesAsync(existing.User)).ToList();
                    var (access, expiresIn) = accessTokens.Create(existing.User, roles);

                    var refreshLifetime = TimeSpan.FromDays(refreshOpts.Value.LifetimeDays);
                    var (_, newPlain) = await refreshTokens.IssueAsync(
                        existing.UserId,
                        DateTime.UtcNow.Add(refreshLifetime),
                        ct);

                    AppendRefreshCookie(http, newPlain, refreshLifetime, env);

                    return Results.Ok(new RefreshResponse(access, expiresIn));
                })
            .AllowAnonymous();

        group.MapPost(
                "/logout",
                async Task<IResult> (
                    IRefreshTokenService refreshTokens,
                    HttpContext http,
                    IHostEnvironment env,
                    CancellationToken ct) =>
                {
                    if (http.Request.Cookies.TryGetValue(AuthConstants.RefreshTokenCookieName, out var plain) &&
                        !string.IsNullOrWhiteSpace(plain))
                    {
                        var token = await refreshTokens.FindActiveAsync(plain, ct);
                        if (token is not null)
                            await refreshTokens.RevokeAsync(token, ct);
                    }

                    ClearRefreshCookie(http, env);
                    return Results.NoContent();
                })
            .AllowAnonymous();

        return app;
    }

    private static void AppendRefreshCookie(HttpContext http, string refreshToken, TimeSpan maxAge, IHostEnvironment env)
    {
        http.Response.Cookies.Append(
            AuthConstants.RefreshTokenCookieName,
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = env.IsProduction(),
                SameSite = SameSiteMode.Lax,
                MaxAge = maxAge,
                Path = "/"
            });
    }

    private static void ClearRefreshCookie(HttpContext http, IHostEnvironment env)
    {
        http.Response.Cookies.Delete(
            AuthConstants.RefreshTokenCookieName,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = env.IsProduction(),
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });
    }

    public static IEndpointRouteBuilder MapProtectedSample(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "/api/me",
                (ClaimsPrincipal user) =>
                {
                    var id = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
                    var email = user.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
                    var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
                    if (string.IsNullOrEmpty(id))
                        return Results.Unauthorized();
                    return Results.Ok(new MeResponse(id, email, roles));
                })
            .RequireAuthorization();

        return app;
    }
}
