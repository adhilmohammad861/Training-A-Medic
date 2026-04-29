using Microsoft.EntityFrameworkCore;
using training.a.medic.exam.api.src.config.database;
using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.repositories;

public class TestRepository : ITestRepository
{
    private readonly AppDbContext _context;

    public TestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Test> CreateAsync(Test test)
    {
        _context.Tests.Add(test);
        await _context.SaveChangesAsync();
        return test;
    }

    public async Task<PagedResult<Test>> GetAllAsync(TestQueryParams queryParams)
    {
        var query = _context.Tests
            .Include(t => t.TrainingCenter)
            .Include(t => t.TestQuestions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
            query = query.Where(t => t.Status == queryParams.Status.ToLower());

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync();

        return new PagedResult<Test>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<Test?> GetByIdAsync(Guid id)
    {
        return await _context.Tests
            .Include(t => t.TrainingCenter)
            .Include(t => t.TestQuestions.OrderBy(tq => tq.Order))
                .ThenInclude(tq => tq.Question)
                    .ThenInclude(q => q.Kpi)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Test> UpdateAsync(Test test)
    {
        test.UpdatedAt = DateTime.UtcNow;
        _context.Tests.Update(test);
        await _context.SaveChangesAsync();
        return test;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var test = await _context.Tests.FindAsync(id);
        if (test is null) return false;
        _context.Tests.Remove(test);
        await _context.SaveChangesAsync();
        return true;
    }
}
