using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Training.A.Medic.Auth.Api.Data;

namespace Training.A.Medic.Auth.Api.Services;

public interface IRefreshTokenService
{
    Task<(RefreshToken Entity, string PlainToken)> IssueAsync(string userId, DateTime expiresUtc, CancellationToken ct);

    Task<RefreshToken?> FindActiveAsync(string plainToken, CancellationToken ct);

    Task RevokeAsync(RefreshToken token, CancellationToken ct);

    static string Hash(string plainToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plainToken)));
}

public sealed class RefreshTokenService(AppDbContext db) : IRefreshTokenService
{
    public async Task<(RefreshToken Entity, string PlainToken)> IssueAsync(
        string userId,
        DateTime expiresUtc,
        CancellationToken ct)
    {
        var plain = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var hash = IRefreshTokenService.Hash(plain);
        var entity = new RefreshToken
        {
            UserId = userId,
            TokenHash = hash,
            ExpiresUtc = expiresUtc
        };
        db.RefreshTokens.Add(entity);
        await db.SaveChangesAsync(ct);
        return (entity, plain);
    }

    public async Task<RefreshToken?> FindActiveAsync(string plainToken, CancellationToken ct)
    {
        var hash = IRefreshTokenService.Hash(plainToken);
        var now = DateTime.UtcNow;
        return await db.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(
                x => x.TokenHash == hash && x.RevokedUtc == null && x.ExpiresUtc > now,
                ct);
    }

    public async Task RevokeAsync(RefreshToken token, CancellationToken ct)
    {
        if (token.RevokedUtc != null)
            return;
        token.RevokedUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}
