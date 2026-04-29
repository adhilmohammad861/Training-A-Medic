using System.Text.Json;

namespace training.a.medic.exam.api.src.dtos;

public class QuestionDetailDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid KpiId { get; set; }
    public string KpiName { get; set; } = string.Empty;
    public Guid TrainingCenterId { get; set; }
    public string TrainingCenterName { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public JsonElement? AnswerOptions { get; set; }
    public JsonElement? ScoreCriteria { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
