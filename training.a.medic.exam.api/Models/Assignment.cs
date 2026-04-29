namespace TrainingAMedic.Exam.Api.Models;

public class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TestId { get; set; }
    public Guid? StudentId { get; set; }   // null when assigning to a batch
    public Guid? BatchId { get; set; }     // null when assigning to a student
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public AssignmentStatus Status { get; set; } = AssignmentStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation
    public Test Test { get; set; } = null!;
    public Student? Student { get; set; }
    public Batch? Batch { get; set; }
    public ICollection<Answer> Answers { get; set; } = [];
    public ICollection<Violation> Violations { get; set; } = [];
}

public enum AssignmentStatus
{
    Active,
    Expired,
    Cancelled,
    Completed
}
