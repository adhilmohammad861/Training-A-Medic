namespace training.a.medic.exam.api.src.dtos;

public class TestQueryParams
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Status { get; set; } // draft, published
}
