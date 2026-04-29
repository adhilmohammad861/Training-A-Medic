using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.repositories;

public interface IAssignmentRepository
{
    Task<Assignment> CreateAsync(Assignment assignment);
    Task<List<Assignment>> GetByStudentIdAsync(string studentId, AssignmentQueryParams queryParams);
    Task<Assignment?> GetByIdAsync(Guid id);
    Task<Assignment> UpdateAsync(Assignment assignment);
}
