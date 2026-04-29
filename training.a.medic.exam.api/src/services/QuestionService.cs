using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;
using training.a.medic.exam.api.src.repositories;

namespace training.a.medic.exam.api.src.services;

public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _repository;

    public QuestionService(IQuestionRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<QuestionListDto>> GetAllAsync(QuestionQueryParams queryParams)
    {
        var pagedResult = await _repository.GetAllAsync(queryParams);

        return new PagedResult<QuestionListDto>
        {
            Items = pagedResult.Items.Select(MapToListDto),
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize
        };
    }

    public async Task<QuestionDetailDto?> GetByIdAsync(Guid id)
    {
        var question = await _repository.GetByIdAsync(id);
        return question is null ? null : MapToDetailDto(question);
    }

    private static QuestionListDto MapToListDto(Question q) => new()
    {
        Id = q.Id,
        Content = q.Content.Length > 200 ? q.Content[..200] + "..." : q.Content,
        KpiId = q.KpiId,
        KpiName = q.Kpi?.Name ?? string.Empty,
        Difficulty = q.Difficulty,
        Status = q.Status,
        CreatedAt = q.CreatedAt
    };

    private static QuestionDetailDto MapToDetailDto(Question q) => new()
    {
        Id = q.Id,
        Content = q.Content,
        KpiId = q.KpiId,
        KpiName = q.Kpi?.Name ?? string.Empty,
        TrainingCenterId = q.TrainingCenterId,
        TrainingCenterName = q.TrainingCenter?.Name ?? string.Empty,
        Difficulty = q.Difficulty,
        Status = q.Status,
        AnswerOptions = q.AnswerOptions?.RootElement,
        ScoreCriteria = q.ScoreCriteria?.RootElement,
        CreatedAt = q.CreatedAt,
        UpdatedAt = q.UpdatedAt
    };
}
