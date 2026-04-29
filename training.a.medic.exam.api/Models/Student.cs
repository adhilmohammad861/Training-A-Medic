namespace TrainingAMedic.Exam.Api.Models;

// Mock student — replace with AUTH-003 User Management data when ready
public class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Guid TrainingCenterId { get; set; }

    public ICollection<Assignment> Assignments { get; set; } = [];
}
