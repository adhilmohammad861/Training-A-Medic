namespace training.a.medic.exam.api.src.models;

public class TestQuestion
{
    public Guid Id { get; set; }
    public Guid TestId { get; set; }
    public Guid QuestionId { get; set; }
    public int Order { get; set; }
    public int TimerSeconds { get; set; } = 120; // 2-minute timer enforced per question

    public Test Test { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
