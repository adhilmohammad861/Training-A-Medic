namespace Training.A.Medic.Auth.Api.Models;

public class Batch
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }

    public required string TrainingCenterId { get; set; }

    public string Status { get; set; } = "Active";

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;

    public ICollection<BatchStudent> Students { get; set; } = [];
}
