namespace TrainingAMedic.Exam.Api.Models;

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty; // "A", "B", "C", or "D"
    public int TimerSeconds { get; set; } = 120; // 2-minute per-question rule

    public ICollection<TestQuestion> TestQuestions { get; set; } = [];
}
