namespace TrainingAMedic.Exam.Api.Models;

public class TestQuestion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TestId { get; set; }
    public Guid QuestionId { get; set; }
    public int OrderIndex { get; set; }

    public Test Test { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
