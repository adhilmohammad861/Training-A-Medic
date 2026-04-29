namespace training.a.medic.exam.api.src.models;

public class Assignment
{
    public Guid Id { get; set; }
    public Guid TestId { get; set; }
    public string StudentId { get; set; } = string.Empty;  // matches JWT sub claim
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    public DateTime Deadline { get; set; }
    public string Status { get; set; } = "pending"; // pending, completed, missed

    public Test Test { get; set; } = null!;
}
