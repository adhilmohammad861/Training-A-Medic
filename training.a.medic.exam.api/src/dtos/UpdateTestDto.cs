namespace training.a.medic.exam.api.src.dtos;

public class UpdateTestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // draft or published
    public List<Guid> QuestionIds { get; set; } = new(); // ordered list — position = order
}
