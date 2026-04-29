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
    /// <summary>
    /// GET /api/questions — returns the mock question bank.
    /// TODO: When EXAM-001 is ready, replace this with an HTTP call to their API.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<QuestionDto>>> GetAll()
    {
        var user = authService.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var questions = await db.Questions
            .OrderBy(q => q.Topic)
            .ThenBy(q => q.Text)
            .Select(q => new QuestionDto(
                q.Id, q.Text, q.Topic,
                q.OptionA, q.OptionB, q.OptionC, q.OptionD,
                q.TimerSeconds))
            .ToListAsync();

        return Ok(questions);
    }

    private string? GetBearerToken()
    {
        var auth = Request.Headers.Authorization.FirstOrDefault();
        return auth?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true
            ? auth["Bearer ".Length..]
            : auth;
    }
}
