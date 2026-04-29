namespace training.a.medic.exam.api.src.dtos;

public class QuestionQueryParams
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public Guid? KpiId { get; set; }
    public string? Difficulty { get; set; }
    public string? Keyword { get; set; }
}
