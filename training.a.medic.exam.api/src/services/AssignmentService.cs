using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;
using training.a.medic.exam.api.src.repositories;

namespace training.a.medic.exam.api.src.services;

public class AssignmentService : IAssignmentService
{
    private readonly IAssignmentRepository _repo;

    public AssignmentService(IAssignmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<AssignmentListDto> CreateAsync(CreateAssignmentDto dto)
    {
        var assignment = new Assignment
        {
            Id = Guid.NewGuid(),
            TestId = dto.TestId,
            StudentId = dto.StudentId,
            Deadline = dto.Deadline,
            AssignedDate = DateTime.UtcNow,
            Status = "pending"
        };

        var created = await _repo.CreateAsync(assignment);
        return MapToDto(created);
    }

    public async Task<List<AssignmentListDto>> GetByStudentIdAsync(string studentId, AssignmentQueryParams queryParams)
    {
        var assignments = await _repo.GetByStudentIdAsync(studentId, queryParams);

        // Compute effective status: if pending but deadline has passed → missed
        var now = DateTime.UtcNow;
        return assignments.Select(a =>
        {
            var dto = MapToDto(a);
            if (a.Status == "pending" && a.Deadline < now)
                dto.Status = "missed";
            return dto;
        }).ToList();
    }

    private static AssignmentListDto MapToDto(Assignment a) => new()
    {
        Id = a.Id,
        TestId = a.TestId,
        TestTitle = a.Test?.Title ?? string.Empty,
        TestDescription = a.Test?.Description ?? string.Empty,
        StudentId = a.StudentId,
        AssignedDate = a.AssignedDate,
        Deadline = a.Deadline,
        Status = a.Status
    };
}
