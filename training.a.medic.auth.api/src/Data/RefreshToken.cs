using Training.A.Medic.Auth.Api.Models;

namespace Training.A.Medic.Auth.Api.Data;

public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public required string TokenHash { get; set; }

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresUtc { get; set; }

    public DateTime? RevokedUtc { get; set; }
}
