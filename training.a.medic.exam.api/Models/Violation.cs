namespace TrainingAMedic.Exam.Api.Models;

public class Violation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssignmentId { get; set; }
    public string Type { get; set; } = string.Empty; // "TabSwitch" | "TimeExpired" | "CopyPaste"
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Assignment Assignment { get; set; } = null!;
}
