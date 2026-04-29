namespace Training.A.Medic.Auth.Api.Models;

public class BatchStudent
{
    public Guid BatchId { get; set; }

    public Batch Batch { get; set; } = null!;

    public required string StudentId { get; set; }

    public ApplicationUser Student { get; set; } = null!;

    public DateTime JoinedUtc { get; set; } = DateTime.UtcNow;
}
