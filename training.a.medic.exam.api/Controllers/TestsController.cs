using TrainingAMedic.Exam.Api.Data;
using TrainingAMedic.Exam.Api.DTOs;
using TrainingAMedic.Exam.Api.Models;
using TrainingAMedic.Exam.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TrainingAMedic.Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(AppDbContext db, IAuthService authService) : ControllerBase
{
    // -------------------------------------------------------
    // POST /api/tests — Create a new test
    // -------------------------------------------------------
    [HttpPost]
    public async Task<ActionResult<TestDetailDto>> Create([FromBody] CreateTestRequest request)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required.");

        var test = new Test
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Status = TestStatus.Draft,
            TrainingCenterId = user.TrainingCenterId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Tests.Add(test);

        if (request.QuestionIds?.Count > 0)
            await AttachQuestions(test.Id, request.QuestionIds);

        await db.SaveChangesAsync();

        var detail = await GetTestDetail(test.Id);
        return CreatedAtAction(nameof(GetById), new { id = test.Id }, detail);
    }

    // -------------------------------------------------------
    // GET /api/tests?page=1&pageSize=10 — List with pagination
    // -------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<PagedResult<TestSummaryDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = db.Tests
            .Where(t => t.TrainingCenterId == user.TrainingCenterId)
            .OrderByDescending(t => t.CreatedAt);

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TestSummaryDto(
                t.Id,
                t.Title,
                t.Description,
                t.Status.ToString(),
                t.TestQuestions.Count,
                t.CreatedAt,
                t.UpdatedAt))
            .ToListAsync();

        return Ok(new PagedResult<TestSummaryDto>(items, page, pageSize, total));
    }

    // -------------------------------------------------------
    // GET /api/tests/{id} — Get test details with questions
    // -------------------------------------------------------
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TestDetailDto>> GetById(Guid id)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var detail = await GetTestDetail(id);
        if (detail is null) return NotFound();

        return Ok(detail);
    }

    // -------------------------------------------------------
    // PUT /api/tests/{id} — Update test (title, desc, status, questions)
    // -------------------------------------------------------
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TestDetailDto>> Update(Guid id, [FromBody] UpdateTestRequest request)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title is required.");

        var test = await db.Tests
            .Include(t => t.TestQuestions)
            .FirstOrDefaultAsync(t => t.Id == id && t.TrainingCenterId == user.TrainingCenterId);

        if (test is null) return NotFound();

        test.Title = request.Title.Trim();
        test.Description = request.Description?.Trim() ?? string.Empty;
        test.Status = request.Status;
        test.UpdatedAt = DateTime.UtcNow;

        // Replace questions with new ordered list
        db.TestQuestions.RemoveRange(test.TestQuestions);
        if (request.QuestionIds?.Count > 0)
            await AttachQuestions(test.Id, request.QuestionIds);

        await db.SaveChangesAsync();

        var detail = await GetTestDetail(test.Id);
        return Ok(detail);
    }

    // -------------------------------------------------------
    // DELETE /api/tests/{id} — Delete a test
    // -------------------------------------------------------
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var test = await db.Tests
            .FirstOrDefaultAsync(t => t.Id == id && t.TrainingCenterId == user.TrainingCenterId);

        if (test is null) return NotFound();

        db.Tests.Remove(test);
        await db.SaveChangesAsync();

        return NoContent();
    }

    // -------------------------------------------------------
    // Helpers
    // -------------------------------------------------------
    private string? GetBearerToken()
    {
        var auth = Request.Headers.Authorization.FirstOrDefault();
        return auth?.StartsWith("Bearer ") == true ? auth["Bearer ".Length..] : null;
    }

    private async Task AttachQuestions(Guid testId, List<Guid> questionIds)
    {
        // Validate all IDs exist
        var existingIds = await db.Questions
            .Where(q => questionIds.Contains(q.Id))
            .Select(q => q.Id)
            .ToListAsync();

        var invalid = questionIds.Except(existingIds).ToList();
        if (invalid.Count > 0)
            throw new InvalidOperationException($"Question IDs not found: {string.Join(", ", invalid)}");

        var junctions = questionIds
            .Select((qId, index) => new TestQuestion
            {
                TestId = testId,
                QuestionId = qId,
                OrderIndex = index
            })
            .ToList();

        db.TestQuestions.AddRange(junctions);
    }

    private async Task<TestDetailDto?> GetTestDetail(Guid id)
    {
        var test = await db.Tests
            .Include(t => t.TestQuestions)
                .ThenInclude(tq => tq.Question)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (test is null) return null;

        var questions = test.TestQuestions
            .OrderBy(tq => tq.OrderIndex)
            .Select(tq => new QuestionDto(
                tq.Question.Id,
                tq.Question.Text,
                tq.Question.Topic,
                tq.Question.OptionA,
                tq.Question.OptionB,
                tq.Question.OptionC,
                tq.Question.OptionD,
                tq.Question.TimerSeconds))
            .ToList();

        return new TestDetailDto(
            test.Id,
            test.Title,
            test.Description,
            test.Status.ToString(),
            test.CreatedAt,
            test.UpdatedAt,
            questions);
    }
}
