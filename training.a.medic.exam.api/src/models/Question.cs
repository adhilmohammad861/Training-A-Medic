using System.Text.Json;

namespace training.a.medic.exam.api.src.models;

public class Question
{
    public Guid Id { get; set; }
    public Guid KpiId { get; set; }
    public Guid TrainingCenterId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty; // easy, medium, hard
    public JsonDocument? AnswerOptions { get; set; }
    public JsonDocument? ScoreCriteria { get; set; }
    public string Status { get; set; } = "draft"; // draft, approved, rejected
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Kpi Kpi { get; set; } = null!;
    public TrainingCenter TrainingCenter { get; set; } = null!;
}
