namespace TrainingAMedic.Exam.Api.Services;

/// <summary>
/// Mock implementation — accepts any Bearer token and returns a hardcoded admin.
/// TODO: Replace with JwtAuthService once AUTH-002 is integrated.
/// </summary>
public class MockAuthService : IAuthService
{
    private static readonly AdminUser HardcodedAdmin = new()
    {
        Id = new Guid("AAAAAAAA-0000-0000-0000-000000000001"),
        Name = "Mohammad Adhil",
        Role = "Admin",
        TrainingCenterId = new Guid("CCCCCCCC-0000-0000-0000-000000000001")
    };

    public AdminUser? GetCurrentUser(string? bearerToken)
    {
        // DEV MODE: always return the hardcoded admin — no token required.
        // TODO: Replace with JwtAuthService once AUTH-002 is integrated.
        return HardcodedAdmin;
    }
}
