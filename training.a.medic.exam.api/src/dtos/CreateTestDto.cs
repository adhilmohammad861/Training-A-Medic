namespace training.a.medic.exam.api.src.dtos;

public class CreateTestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid TrainingCenterId { get; set; }
    public List<Guid> QuestionIds { get; set; } = new();
}
