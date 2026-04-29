namespace TrainingAMedic.Exam.Api.Models;

public class Test
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TestStatus Status { get; set; } = TestStatus.Draft;
    public Guid TrainingCenterId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TestQuestion> TestQuestions { get; set; } = [];
}

public enum TestStatus
{
    Draft,
    Published
}
