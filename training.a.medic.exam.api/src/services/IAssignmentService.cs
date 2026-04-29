using training.a.medic.exam.api.src.dtos;

namespace training.a.medic.exam.api.src.services;

public interface IAssignmentService
{
    Task<AssignmentListDto> CreateAsync(CreateAssignmentDto dto);
    Task<List<AssignmentListDto>> GetByStudentIdAsync(string studentId, AssignmentQueryParams queryParams);
}
