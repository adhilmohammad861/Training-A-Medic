using training.a.medic.exam.api.src.dtos;

namespace training.a.medic.exam.api.src.services;

public interface IQuestionService
{
    Task<PagedResult<QuestionListDto>> GetAllAsync(QuestionQueryParams queryParams);
    Task<QuestionDetailDto?> GetByIdAsync(Guid id);
}
