using training.a.medic.exam.api.src.dtos;

namespace training.a.medic.exam.api.src.services;

public interface ITestService
{
    Task<TestDetailDto> CreateAsync(CreateTestDto dto);
    Task<PagedResult<TestListDto>> GetAllAsync(TestQueryParams queryParams);
    Task<TestDetailDto?> GetByIdAsync(Guid id);
    Task<TestDetailDto?> UpdateAsync(Guid id, UpdateTestDto dto);
    Task<bool> DeleteAsync(Guid id);
}
