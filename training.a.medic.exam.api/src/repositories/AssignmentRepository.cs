using Microsoft.EntityFrameworkCore;
using training.a.medic.exam.api.src.config.database;
using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.repositories;

public class AssignmentRepository : IAssignmentRepository
{
    private readonly AppDbContext _context;

    public AssignmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Assignment> CreateAsync(Assignment assignment)
    {
        _context.Assignments.Add(assignment);
        await _context.SaveChangesAsync();
        return assignment;
    }

    public async Task<List<Assignment>> GetByStudentIdAsync(string studentId, AssignmentQueryParams queryParams)
    {
        var query = _context.Assignments
            .Include(a => a.Test)
            .Where(a => a.StudentId == studentId)
            .AsQueryable();

        // Auto-compute missed: deadline passed and still pending
        var now = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            // For "missed" filter, also include pending that have expired
            if (queryParams.Status == "missed")
                query = query.Where(a => a.Status == "missed" || (a.Status == "pending" && a.Deadline < now));
            else if (queryParams.Status == "pending")
                query = query.Where(a => a.Status == "pending" && a.Deadline >= now);
            else
                query = query.Where(a => a.Status == queryParams.Status);
        }

        return await query
            .OrderByDescending(a => a.AssignedDate)
            .ToListAsync();
    }

    public async Task<Assignment?> GetByIdAsync(Guid id)
    {
        return await _context.Assignments
            .Include(a => a.Test)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Assignment> UpdateAsync(Assignment assignment)
    {
        _context.Assignments.Update(assignment);
        await _context.SaveChangesAsync();
        return assignment;
    }
}
