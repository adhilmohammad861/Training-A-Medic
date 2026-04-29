using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;
using training.a.medic.exam.api.src.repositories;

namespace training.a.medic.exam.api.src.services;

public class TestService : ITestService
{
    private readonly ITestRepository _repository;

    public TestService(ITestRepository repository)
    {
        _repository = repository;
    }

    public async Task<TestDetailDto> CreateAsync(CreateTestDto dto)
    {
        var test = new Test
        {
            Title = dto.Title,
            Description = dto.Description,
            TrainingCenterId = dto.TrainingCenterId,
            Status = "draft",
            TestQuestions = dto.QuestionIds
                .Select((qId, index) => new TestQuestion
                {
                    QuestionId = qId,
                    Order = index + 1,
                    TimerSeconds = 120
                }).ToList()
        };

        var created = await _repository.CreateAsync(test);
        var full = await _repository.GetByIdAsync(created.Id);
        return MapToDetailDto(full!);
    }

    public async Task<PagedResult<TestListDto>> GetAllAsync(TestQueryParams queryParams)
    {
        var paged = await _repository.GetAllAsync(queryParams);
        return new PagedResult<TestListDto>
        {
            Items = paged.Items.Select(MapToListDto),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<TestDetailDto?> GetByIdAsync(Guid id)
    {
        var test = await _repository.GetByIdAsync(id);
        return test is null ? null : MapToDetailDto(test);
    }

    public async Task<TestDetailDto?> UpdateAsync(Guid id, UpdateTestDto dto)
    {
        var test = await _repository.GetByIdAsync(id);
        if (test is null) return null;

        test.Title = dto.Title;
        test.Description = dto.Description;
        test.Status = dto.Status;

        // Replace all test questions with new ordered list
        test.TestQuestions = dto.QuestionIds
            .Select((qId, index) => new TestQuestion
            {
                TestId = test.Id,
                QuestionId = qId,
                Order = index + 1,
                TimerSeconds = 120
            }).ToList();

        var updated = await _repository.UpdateAsync(test);
        var full = await _repository.GetByIdAsync(updated.Id);
        return MapToDetailDto(full!);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static TestListDto MapToListDto(Test t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        QuestionCount = t.TestQuestions.Count,
        CreatedAt = t.CreatedAt
    };

    private static TestDetailDto MapToDetailDto(Test t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        TrainingCenterId = t.TrainingCenterId,
        TrainingCenterName = t.TrainingCenter?.Name ?? string.Empty,
        Questions = t.TestQuestions
            .OrderBy(tq => tq.Order)
            .Select(tq => new TestQuestionDto
            {
                QuestionId = tq.QuestionId,
                Content = tq.Question?.Content ?? string.Empty,
                KpiName = tq.Question?.Kpi?.Name ?? string.Empty,
                Difficulty = tq.Question?.Difficulty ?? string.Empty,
                Order = tq.Order,
                TimerSeconds = tq.TimerSeconds
            }).ToList(),
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
}
