namespace training.a.medic.exam.api.src.dtos;

public class TestQuestionDto
{
    public Guid QuestionId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string KpiName { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public int Order { get; set; }
    public int TimerSeconds { get; set; }
}
