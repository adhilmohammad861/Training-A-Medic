namespace TrainingAMedic.Exam.Api.Models;

public class Answer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssignmentId { get; set; }
    public Guid QuestionId { get; set; }
    public string SelectedOption { get; set; } = string.Empty; // "A" | "B" | "C" | "D"
    public int TimeTakenSeconds { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Assignment Assignment { get; set; } = null!;
    public Question Question { get; set; } = null!;
}
