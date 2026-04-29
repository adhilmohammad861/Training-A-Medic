using TrainingAMedic.Exam.Api.Data;
using TrainingAMedic.Exam.Api.DTOs;
using TrainingAMedic.Exam.Api.Models;
using TrainingAMedic.Exam.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TrainingAMedic.Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssignmentsController(AppDbContext db, IAuthService auth) : ControllerBase
{
    // POST /api/assignments
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAssignmentRequest req)
    {
        var admin = auth.GetCurrentUser(GetBearerToken());

        if (req.StudentId is null && req.BatchId is null)
            return BadRequest(new { error = "Either StudentId or BatchId must be provided." });

        if (req.StudentId is not null && req.BatchId is not null)
            return BadRequest(new { error = "Provide either StudentId or BatchId, not both." });

        if (req.EndDate <= req.StartDate)
            return BadRequest(new { error = "EndDate must be after StartDate." });

        var test = await db.Tests.FindAsync(req.TestId);
        if (test is null) return NotFound(new { error = "Test not found." });
        if (test.Status != TestStatus.Published)
            return BadRequest(new { error = "Only published tests can be assigned." });

        // Duplicate check (student-level only — a student cannot sit the same test twice)
        if (req.StudentId is not null)
        {
            var duplicate = await db.Assignments.AnyAsync(a =>
                a.TestId == req.TestId && a.StudentId == req.StudentId);
            if (duplicate)
                return Conflict(new { error = "This student is already assigned to this test." });
        }

        var assignment = new Assignment
        {
            TestId    = req.TestId,
            StudentId = req.StudentId,
            BatchId   = req.BatchId,
            StartDate = req.StartDate.ToUniversalTime(),
            EndDate   = req.EndDate.ToUniversalTime(),
            Status    = AssignmentStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        db.Assignments.Add(assignment);
        await db.SaveChangesAsync();

        // MOCK notification — Sprint 1: simulates SNS "AssignmentCreated" event.
        // In production this will call snsService.PublishAsync("AssignmentCreated", assignment.Id).
        // Coordinator: Yasin Muhammad (SNS configuration — swap in Sprint 2).
        MockNotificationService.NotifyStudent(
            studentId: assignment.StudentId,
            batchId:   assignment.BatchId,
            testTitle: test.Title,
            startDate: assignment.StartDate,
            endDate:   assignment.EndDate
        );

        var dto = await ToDto(assignment);
        return CreatedAtAction(nameof(GetById), new { id = assignment.Id }, dto);
    }

    // GET /api/assignments?page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var admin = auth.GetCurrentUser(GetBearerToken());
        pageSize = Math.Clamp(pageSize, 1, 100);
        page = Math.Max(page, 1);

        var query = db.Assignments
            .Include(a => a.Test)
            .Include(a => a.Student)
            .Include(a => a.Batch)
            .Where(a => a.Test.TrainingCenterId == admin!.TrainingCenterId)
            .OrderByDescending(a => a.CreatedAt);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        var result = new PagedResult<AssignmentSummaryDto>(
            items.Select(Map).ToList(),
            page, pageSize, total);

        return Ok(result);
    }

    // GET /api/assignments/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var assignment = await db.Assignments
            .Include(a => a.Test)
            .Include(a => a.Student)
            .Include(a => a.Batch)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assignment is null) return NotFound();
        return Ok(Map(assignment));
    }

    // GET /api/assignments/my  — returns assignments for the logged-in student (matched by email)
    [HttpGet("my")]
    public async Task<IActionResult> MyAssignments()
    {
        var user = auth.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        // Resolve the exam_db student record by email.
        // The auth_db userId (JWT sub) is a different GUID — match by email instead.
        var student = await db.Students
            .FirstOrDefaultAsync(s => s.Email == user.Name);

        if (student is null)
            return Ok(Array.Empty<AssignmentSummaryDto>());

        var items = await db.Assignments
            .Include(a => a.Test)
            .Include(a => a.Student)
            .Include(a => a.Batch)
            .Where(a => a.StudentId == student.Id)
            .OrderByDescending(a => a.StartDate)
            .ToListAsync();

        return Ok(items.Select(Map).ToList());
    }

    // GET /api/assignments/{id}/questions — returns questions for a student's assigned test
    [HttpGet("{id:guid}/questions")]
    public async Task<IActionResult> GetQuestions(Guid id)
    {
        var user = auth.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        // Resolve exam_db student by email (JWT sub ≠ exam_db student GUID)
        var student = await db.Students.FirstOrDefaultAsync(s => s.Email == user.Name);
        if (student is null) return Forbid();

        var assignment = await db.Assignments
            .Include(a => a.Test)
                .ThenInclude(t => t.TestQuestions)
                    .ThenInclude(tq => tq.Question)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assignment is null) return NotFound(new { error = "Assignment not found." });

        if (assignment.StudentId != student.Id) return Forbid();

        if (assignment.Status == AssignmentStatus.Expired || assignment.Status == AssignmentStatus.Cancelled)
            return BadRequest(new { error = "This assignment is no longer available." });

        if (DateTime.UtcNow < assignment.StartDate)
            return BadRequest(new { error = "This test has not started yet." });

        var questions = assignment.Test.TestQuestions
            .OrderBy(tq => tq.OrderIndex)
            .Select(tq => new TestQuestionDto(
                tq.Question.Id,
                tq.Question.Text,
                tq.Question.Topic,
                tq.Question.OptionA,
                tq.Question.OptionB,
                tq.Question.OptionC,
                tq.Question.OptionD,
                tq.Question.TimerSeconds
            ))
            .ToList();

        return Ok(new AssignmentQuestionsDto(
            assignment.Id,
            assignment.Test.Title,
            assignment.EndDate,
            questions
        ));
    }

    // POST /api/assignments/{id}/start — student enters the test (marks as InProgress)
    [HttpPost("{id:guid}/start")]
    public async Task<IActionResult> Start(Guid id)
    {
        var user = auth.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var student = await db.Students.FirstOrDefaultAsync(s => s.Email == user.Name);
        if (student is null) return Forbid();

        var assignment = await db.Assignments.FindAsync(id);
        if (assignment is null) return NotFound(new { error = "Assignment not found." });
        if (assignment.StudentId != student.Id) return Forbid();

        if (assignment.Status == AssignmentStatus.Completed)
            return BadRequest(new { error = "This test has already been submitted." });

        if (assignment.Status == AssignmentStatus.Expired || assignment.Status == AssignmentStatus.Cancelled)
            return BadRequest(new { error = "This assignment is no longer available." });

        if (DateTime.UtcNow < assignment.StartDate)
            return BadRequest(new { error = "This test has not started yet." });

        // Idempotent — already in progress is fine
        if (assignment.Status != AssignmentStatus.Completed)
            assignment.Status = AssignmentStatus.Active;

        await db.SaveChangesAsync();
        return Ok(new { message = "Test started." });
    }

    // POST /api/assignments/{id}/answers — record a single answer during the test
    [HttpPost("{id:guid}/answers")]
    public async Task<IActionResult> RecordAnswer(Guid id, [FromBody] SubmitAnswerRequest req)
    {
        var user = auth.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var student = await db.Students.FirstOrDefaultAsync(s => s.Email == user.Name);
        if (student is null) return Forbid();

        var assignment = await db.Assignments.FindAsync(id);
        if (assignment is null) return NotFound(new { error = "Assignment not found." });
        if (assignment.StudentId != student.Id) return Forbid();

        if (assignment.Status == AssignmentStatus.Completed)
            return BadRequest(new { error = "This test has already been submitted." });

        db.Answers.Add(new Answer
        {
            AssignmentId     = id,
            QuestionId       = req.QuestionId,
            SelectedOption   = req.SelectedOption,
            TimeTakenSeconds = req.TimeTakenSeconds,
            AnsweredAt       = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return Ok(new { message = "Answer recorded." });
    }

    // POST /api/assignments/{id}/violations — log a single browser violation event
    [HttpPost("{id:guid}/violations")]
    public async Task<IActionResult> LogViolation(Guid id, [FromBody] LogViolationRequest req)
    {
        var user = auth.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        var student = await db.Students.FirstOrDefaultAsync(s => s.Email == user.Name);
        if (student is null) return Forbid();

        var assignment = await db.Assignments.FindAsync(id);
        if (assignment is null) return NotFound(new { error = "Assignment not found." });
        if (assignment.StudentId != student.Id) return Forbid();

        db.Violations.Add(new Violation
        {
            AssignmentId = id,
            Type         = req.Type,
            OccurredAt   = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return Ok(new { message = "Violation logged." });
    }

    // POST /api/assignments/{id}/complete — student submits answers and marks test as completed
    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteAssignmentRequest req)
    {
        var user = auth.GetCurrentUser(GetBearerToken());
        if (user is null) return Unauthorized();

        // Resolve exam_db student by email (JWT sub ≠ exam_db student GUID)
        var student = await db.Students.FirstOrDefaultAsync(s => s.Email == user.Name);
        if (student is null) return Forbid();

        var assignment = await db.Assignments.FindAsync(id);
        if (assignment is null) return NotFound(new { error = "Assignment not found." });
        if (assignment.StudentId != student.Id) return Forbid();

        if (assignment.Status == AssignmentStatus.Expired || assignment.Status == AssignmentStatus.Cancelled)
            return BadRequest(new { error = "This assignment is no longer available." });

        foreach (var a in req.Answers)
        {
            db.Answers.Add(new Answer
            {
                AssignmentId     = id,
                QuestionId       = a.QuestionId,
                SelectedOption   = a.SelectedOption,
                TimeTakenSeconds = a.TimeTakenSeconds,
                AnsweredAt       = DateTime.UtcNow
            });
        }

        foreach (var v in req.Violations)
        {
            db.Violations.Add(new Violation
            {
                AssignmentId = id,
                Type         = v,
                OccurredAt   = DateTime.UtcNow
            });
        }

        assignment.Status      = AssignmentStatus.Completed;
        assignment.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new { message = "Test submitted successfully." });
    }

    // GET /api/assignments/{id}/answers — admin sees per-question answers
    [HttpGet("{id:guid}/answers")]
    public async Task<IActionResult> GetAnswers(Guid id)
    {
        var admin = auth.GetCurrentUser(GetBearerToken());
        if (admin is null) return Unauthorized();

        var answers = await db.Answers
            .Include(a => a.Question)
            .Where(a => a.AssignmentId == id)
            .OrderBy(a => a.AnsweredAt)
            .Select(a => new AnswerDto(
                a.QuestionId,
                a.Question.Text,
                a.SelectedOption,
                a.TimeTakenSeconds,
                a.AnsweredAt))
            .ToListAsync();

        return Ok(answers);
    }

    // GET /api/assignments/{id}/violations — admin sees violation log
    [HttpGet("{id:guid}/violations")]
    public async Task<IActionResult> GetViolations(Guid id)
    {
        var admin = auth.GetCurrentUser(GetBearerToken());
        if (admin is null) return Unauthorized();

        var violations = await db.Violations
            .Where(v => v.AssignmentId == id)
            .OrderBy(v => v.OccurredAt)
            .Select(v => new ViolationDto(v.Id, v.Type, v.OccurredAt))
            .ToListAsync();

        return Ok(violations);
    }

    // GET /api/assignments/monitor — admin activity monitor list
    [HttpGet("monitor")]
    public async Task<IActionResult> Monitor([FromQuery] string? status = null)
    {
        var admin = auth.GetCurrentUser(GetBearerToken());
        if (admin is null) return Unauthorized();

        var query = db.Assignments
            .Include(a => a.Test)
            .Include(a => a.Student)
            .Include(a => a.Batch)
            .Include(a => a.Violations)
            .Where(a => a.Test.TrainingCenterId == admin.TrainingCenterId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<AssignmentStatus>(status, true, out var parsedStatus))
            query = query.Where(a => a.Status == parsedStatus);

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AssignmentMonitorDto(
                a.Id,
                a.Test.Title,
                a.Student != null ? a.Student.Name : null,
                a.Batch   != null ? a.Batch.Name   : null,
                a.StartDate,
                a.EndDate,
                a.Status.ToString(),
                a.Violations.Count,
                a.CompletedAt))
            .ToListAsync();

        return Ok(items);
    }

    // DELETE /api/assignments/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var assignment = await db.Assignments.FindAsync(id);
        if (assignment is null) return NotFound();

        db.Assignments.Remove(assignment);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // -------------------------------------------------------
    // Helpers
    // -------------------------------------------------------
    private string? GetBearerToken()
    {
        var h = Request.Headers.Authorization.FirstOrDefault();
        return h?.StartsWith("Bearer ") == true ? h["Bearer ".Length..] : null;
    }

    private static AssignmentSummaryDto Map(Assignment a) => new(
        a.Id,
        a.TestId,
        a.Test?.Title ?? string.Empty,
        a.StudentId,
        a.Student?.Name,
        a.BatchId,
        a.Batch?.Name,
        a.StartDate,
        a.EndDate,
        a.Status,
        a.CreatedAt
    );

    private async Task<AssignmentSummaryDto> ToDto(Assignment a)
    {
        var loaded = await db.Assignments
            .Include(x => x.Test)
            .Include(x => x.Student)
            .Include(x => x.Batch)
            .FirstAsync(x => x.Id == a.Id);
        return Map(loaded);
    }
}
