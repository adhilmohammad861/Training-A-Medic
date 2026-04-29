using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.repositories;

public interface IQuestionRepository
{
    Task<PagedResult<Question>> GetAllAsync(QuestionQueryParams queryParams);
    Task<Question?> GetByIdAsync(Guid id);
}
