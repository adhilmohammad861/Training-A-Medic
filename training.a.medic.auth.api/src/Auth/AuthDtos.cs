namespace Training.A.Medic.Auth.Api.Auth;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(
    string AccessToken,
    int ExpiresInSeconds,
    string UserId,
    string Email,
    IReadOnlyList<string> Roles);

public sealed record RefreshResponse(string AccessToken, int ExpiresInSeconds);

public sealed record MeResponse(string UserId, string Email, IReadOnlyList<string> Roles);
