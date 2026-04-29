namespace Training.A.Medic.Auth.Api.Users;

public sealed record CreateUserRequest(
    string FullName,
    string Email,
    string Password,
    string Role);

public sealed record UpdateUserRequest(
    string? FullName,
    string? Email,
    string? Role);

public sealed record UserResponse(
    string Id,
    string? FullName,
    string Email,
    IReadOnlyList<string> Roles,
    string Status);

public sealed record UsersListResponse(
    IReadOnlyList<UserResponse> Items,
    int TotalCount,
    int Page,
    int PageSize);
