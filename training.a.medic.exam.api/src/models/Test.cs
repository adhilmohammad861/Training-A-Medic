namespace training.a.medic.exam.api.src.models;

public class Test
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "draft"; // draft, published
    public Guid TrainingCenterId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public TrainingCenter TrainingCenter { get; set; } = null!;
    public ICollection<TestQuestion> TestQuestions { get; set; } = new List<TestQuestion>();
}
