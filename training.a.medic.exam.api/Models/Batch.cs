namespace TrainingAMedic.Exam.Api.Models;

// Mock batch — replace with AUTH-007 Batch Management data when ready
public class Batch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public Guid TrainingCenterId { get; set; }

    public ICollection<Assignment> Assignments { get; set; } = [];
}
