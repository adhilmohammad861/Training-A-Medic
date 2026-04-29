namespace training.a.medic.exam.api.src.dtos;

public class QuestionListDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid KpiId { get; set; }
    public string KpiName { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
