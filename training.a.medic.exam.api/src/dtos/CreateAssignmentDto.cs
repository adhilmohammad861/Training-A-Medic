namespace training.a.medic.exam.api.src.dtos;

public class CreateAssignmentDto
{
    public Guid TestId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
}
