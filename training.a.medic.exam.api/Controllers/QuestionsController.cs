using TrainingAMedic.Exam.Api.Data;
using TrainingAMedic.Exam.Api.DTOs;
using TrainingAMedic.Exam.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TrainingAMedic.Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController(AppDbContext db, IAuthService authService) : ControllerBase
{
    // GET /api/questions?page=1&pageSize=20&topic=Cardiology&search=chest
    [HttpGet]
    public async Task<ActionResult<PagedResult<QuestionBankDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? topic = null,
        [FromQuery] string? search = null)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        pageSize = Math.Clamp(pageSize, 1, 100);
        page = Math.Max(page, 1);

        var query = db.Questions.AsQueryable();

        if (!string.IsNullOrWhiteSpace(topic))
            query = query.Where(q => q.Topic == topic);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(q => q.Text.ToLower().Contains(term) || q.Topic.ToLower().Contains(term));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(q => q.Topic)
            .ThenBy(q => q.Text)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(q => new QuestionBankDto(
                q.Id, q.Text, q.Topic,
                q.OptionA, q.OptionB, q.OptionC, q.OptionD,
                q.CorrectAnswer, q.TimerSeconds))
            .ToListAsync();

        return Ok(new PagedResult<QuestionBankDto>(items, page, pageSize, total));
    }

    // GET /api/questions/topics — distinct topic list for filter dropdown
    [HttpGet("topics")]
    public async Task<ActionResult<List<string>>> GetTopics()
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var topics = await db.Questions
            .Select(q => q.Topic)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();

        return Ok(topics);
    }

    // GET /api/questions/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<QuestionBankDto>> GetById(Guid id)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var q = await db.Questions.FindAsync(id);
        if (q is null) return NotFound(new { error = "Question not found." });

        return Ok(new QuestionBankDto(
            q.Id, q.Text, q.Topic,
            q.OptionA, q.OptionB, q.OptionC, q.OptionD,
            q.CorrectAnswer, q.TimerSeconds));
    }

    private string? GetBearerToken()
    {
        var auth = Request.Headers.Authorization.FirstOrDefault();
        return auth?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true
            ? auth["Bearer ".Length..]
            : auth;
    }
}
