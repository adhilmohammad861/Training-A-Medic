using System.IdentityModel.Tokens.Jwt;

namespace TrainingAMedic.Exam.Api.Services;

/// <summary>
/// Real JWT implementation — reads claims from the Bearer token issued by AUTH-002.
/// Token claims from training.a.medic.ui/src/auth/jwt.ts:
///   sub   → userId (Guid)
///   email → user email
///   http://schemas.microsoft.com/ws/2008/06/identity/claims/role → role(s)
///   trainingCenterId → training center (custom claim — agree with AUTH-002 team)
/// </summary>
public class JwtAuthService : IAuthService
{
    private const string RoleClaim =
        "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
    private const string TrainingCenterClaim = "trainingCenterId";

    // Fallback TrainingCenterId used when the token doesn't carry one yet.
    // Remove this once AUTH-002 adds trainingCenterId to the token.
    private static readonly Guid FallbackTrainingCenterId =
        new("CCCCCCCC-0000-0000-0000-000000000001");

    public AdminUser? GetCurrentUser(string? bearerToken)
    {
        if (string.IsNullOrWhiteSpace(bearerToken))
            return null;

        try
        {
            var handler = new JwtSecurityTokenHandler();

            // Read without validating signature — signature is already validated by
            // ASP.NET Core JWT middleware (UseAuthentication). We just read claims here.
            if (!handler.CanReadToken(bearerToken))
                return null;

            var jwt = handler.ReadJwtToken(bearerToken);

            var sub = jwt.Subject; // userId
            if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var userId))
                return null;

            var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value ?? string.Empty;

            var roles = jwt.Claims
                .Where(c => c.Type == RoleClaim || c.Type == "role")
                .Select(c => c.Value)
                .ToList();

            // Try to read trainingCenterId from token claim
            var tcClaim = jwt.Claims.FirstOrDefault(c => c.Type == TrainingCenterClaim)?.Value;
            var trainingCenterId = Guid.TryParse(tcClaim, out var tcGuid)
                ? tcGuid
                : FallbackTrainingCenterId; // fallback until AUTH-002 adds this claim

            return new AdminUser
            {
                Id = userId,
                Name = email,
                Role = roles.FirstOrDefault() ?? "Admin",
                TrainingCenterId = trainingCenterId
            };
        }
        catch
        {
            return null;
        }
    }
}
