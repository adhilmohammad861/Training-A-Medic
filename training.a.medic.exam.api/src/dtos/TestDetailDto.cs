namespace training.a.medic.exam.api.src.dtos;

public class TestDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid TrainingCenterId { get; set; }
    public string TrainingCenterName { get; set; } = string.Empty;
    public List<TestQuestionDto> Questions { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
