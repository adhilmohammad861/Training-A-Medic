using TrainingAMedic.Exam.Api.Data;
using TrainingAMedic.Exam.Api.DTOs;
using TrainingAMedic.Exam.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace TrainingAMedic.Exam.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(AppDbContext db, IAuthService auth, IHttpClientFactory httpClientFactory, IConfiguration config) : ControllerBase
{
    // GET /api/students
    // Fetches students from AUTH-003 User Management API (role=Student).
    // Falls back to seeded mock students if AUTH-003 is not reachable.
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var admin = auth.GetCurrentUser(GetBearerToken());

        // Try AUTH-003 real users API first
        var authApiBase = config["AuthApi:BaseUrl"] ?? "http://localhost:5037";
        try
        {
            var client = httpClientFactory.CreateClient("AuthApi");
            var token = GetBearerToken();
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync(
                $"{authApiBase}/users?role=Student&pageSize=200");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var students = doc.RootElement
                    .GetProperty("items")
                    .EnumerateArray()
                    .Select(u => new StudentDto(
                        Guid.Parse(u.GetProperty("id").GetString()!),
                        u.GetProperty("fullName").GetString() ?? u.GetProperty("email").GetString()!,
                        u.GetProperty("email").GetString()!
                    ))
                    .ToList();
                return Ok(students);
            }
        }
        catch
        {
            // AUTH-003 not available — fall back to seeded mock students below
        }

        // Fallback: return seeded mock students from local DB
        // TODO: Remove this once AUTH-003 is consistently available
        var mockStudents = await db.Students
            .Where(s => admin == null || s.TrainingCenterId == admin.TrainingCenterId)
            .OrderBy(s => s.Name)
            .Select(s => new StudentDto(s.Id, s.Name, s.Email))
            .ToListAsync();
        return Ok(mockStudents);
    }

    private string? GetBearerToken()
    {
        var h = Request.Headers.Authorization.FirstOrDefault();
        return h?.StartsWith("Bearer ") == true ? h["Bearer ".Length..] : null;
    }
}
