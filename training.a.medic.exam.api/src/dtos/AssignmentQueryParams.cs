namespace training.a.medic.exam.api.src.dtos;

public class AssignmentQueryParams
{
    public string? Status { get; set; }   // pending, completed, missed
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
