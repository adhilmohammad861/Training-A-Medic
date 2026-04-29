namespace TrainingAMedic.Exam.Api.Services;

public class AdminUser
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public Guid TrainingCenterId { get; set; }
}

/// <summary>
/// Auth abstraction — swap MockAuthService for JwtAuthService
/// once AUTH-002 shares the JWT secret/public key (no controller changes needed).
/// </summary>
public interface IAuthService
{
    AdminUser? GetCurrentUser(string? bearerToken);
}
