using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Training.A.Medic.Auth.Api.Models;
using Training.A.Medic.Auth.Api.Options;

namespace Training.A.Medic.Auth.Api.Services;

public interface IAccessTokenFactory
{
    (string Token, int ExpiresInSeconds) Create(ApplicationUser user, IReadOnlyCollection<string> roles);
}

public sealed class AccessTokenFactory(IOptions<JwtOptions> jwtOptions) : IAccessTokenFactory
{
    private readonly JwtOptions _options = jwtOptions.Value;

    public (string Token, int ExpiresInSeconds) Create(ApplicationUser user, IReadOnlyCollection<string> roles)
    {
        if (string.IsNullOrWhiteSpace(_options.SigningKey))
            throw new InvalidOperationException("Jwt:SigningKey is not configured.");

        var expires = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: creds);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.WriteToken(token);
        var expiresIn = (int)(expires - DateTime.UtcNow).TotalSeconds;
        return (jwt, expiresIn);
    }
}
