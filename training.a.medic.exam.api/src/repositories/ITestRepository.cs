using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.repositories;

public interface ITestRepository
{
    Task<Test> CreateAsync(Test test);
    Task<PagedResult<Test>> GetAllAsync(TestQueryParams queryParams);
    Task<Test?> GetByIdAsync(Guid id);
    Task<Test> UpdateAsync(Test test);
    Task<bool> DeleteAsync(Guid id);
}
