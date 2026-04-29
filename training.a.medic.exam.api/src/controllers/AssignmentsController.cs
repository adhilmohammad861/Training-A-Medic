using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using training.a.medic.exam.api.src.dtos;
using training.a.medic.exam.api.src.services;

namespace training.a.medic.exam.api.src.controllers;

[ApiController]
[Route("api")]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _service;

    public AssignmentsController(IAssignmentService service)
    {
        _service = service;
    }

    /// <summary>Admin assigns a published test to a student with a deadline.</summary>
    [HttpPost("assignments")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAssignment([FromBody] CreateAssignmentDto dto)
    {
        if (dto.TestId == Guid.Empty)
            return BadRequest(new { error = "TestId is required." });

        if (string.IsNullOrWhiteSpace(dto.StudentId))
            return BadRequest(new { error = "StudentId is required." });

        if (dto.Deadline <= DateTime.UtcNow)
            return BadRequest(new { error = "Deadline must be in the future." });

        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetStudentAssignments), new { studentId = result.StudentId }, result);
    }

    /// <summary>Student views their own assigned tests grouped by status.</summary>
    [HttpGet("students/{studentId}/assignments")]
    [Authorize(Roles = "Student,Admin")]
    public async Task<IActionResult> GetStudentAssignments(string studentId, [FromQuery] AssignmentQueryParams queryParams)
    {
        // Security: students can only see their own assignments
        var callerRole = User.FindFirstValue(ClaimTypes.Role)
                         ?? User.FindFirstValue("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                         ?? string.Empty;

        if (!callerRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            var callerStudentId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                                  ?? User.FindFirstValue("sub")
                                  ?? string.Empty;

            if (!callerStudentId.Equals(studentId, StringComparison.OrdinalIgnoreCase))
                return Forbid();
        }

        var assignments = await _service.GetByStudentIdAsync(studentId, queryParams);

        // Group by effective status for the dashboard
        var grouped = new
        {
            pending = assignments.Where(a => a.Status == "pending").ToList(),
            upcoming = assignments.Where(a => a.Status == "pending" &&
                                              a.Deadline > DateTime.UtcNow &&
                                              a.Deadline <= DateTime.UtcNow.AddDays(7)).ToList(),
            completed = assignments.Where(a => a.Status == "completed").ToList(),
            missed = assignments.Where(a => a.Status == "missed").ToList()
        };

        return Ok(new { studentId, assignments, grouped });
    }
}
