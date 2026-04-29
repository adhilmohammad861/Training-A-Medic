using TrainingAMedic.Exam.Api.Data;
using TrainingAMedic.Exam.Api.DTOs;
using TrainingAMedic.Exam.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TrainingAMedic.Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BatchesController(AppDbContext db, IAuthService auth) : ControllerBase
{
    // GET /api/batches  — returns seeded mock batches for UI dropdowns
    // TODO: swap with real AUTH-007 Batch Management data when available
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var admin = auth.GetCurrentUser(GetBearerToken());
        var batches = await db.Batches
            .Where(b => b.TrainingCenterId == admin!.TrainingCenterId)
            .OrderBy(b => b.Name)
            .Select(b => new BatchDto(b.Id, b.Name))
            .ToListAsync();
        return Ok(batches);
    }

    private string? GetBearerToken()
    {
        var h = Request.Headers.Authorization.FirstOrDefault();
        return h?.StartsWith("Bearer ") == true ? h["Bearer ".Length..] : null;
    }
}
