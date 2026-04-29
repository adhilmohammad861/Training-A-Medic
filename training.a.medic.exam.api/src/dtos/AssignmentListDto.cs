namespace training.a.medic.exam.api.src.dtos;

public class AssignmentListDto
{
    public Guid Id { get; set; }
    public Guid TestId { get; set; }
    public string TestTitle { get; set; } = string.Empty;
    public string TestDescription { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = string.Empty;
}
