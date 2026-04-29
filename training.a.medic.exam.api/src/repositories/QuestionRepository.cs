using Microsoft.EntityFrameworkCore;
using training.a.medic.exam.api.src.config.database;
using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.models;

namespace training.a.medic.exam.api.src.repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;

    public QuestionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Question>> GetAllAsync(QuestionQueryParams queryParams)
    {
        var query = _context.Questions
            .Include(q => q.Kpi)
            .Include(q => q.TrainingCenter)
            .Where(q => q.Status == "approved")
            .AsQueryable();

        if (queryParams.KpiId.HasValue)
            query = query.Where(q => q.KpiId == queryParams.KpiId.Value);

        if (!string.IsNullOrWhiteSpace(queryParams.Difficulty))
            query = query.Where(q => q.Difficulty == queryParams.Difficulty.ToLower());

        if (!string.IsNullOrWhiteSpace(queryParams.Keyword))
            query = query.Where(q => EF.Functions.ILike(q.Content, $"%{queryParams.Keyword}%"));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync();

        return new PagedResult<Question>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<Question?> GetByIdAsync(Guid id)
    {
        return await _context.Questions
            .Include(q => q.Kpi)
            .Include(q => q.TrainingCenter)
            .FirstOrDefaultAsync(q => q.Id == id && q.Status == "approved");
    }
}
