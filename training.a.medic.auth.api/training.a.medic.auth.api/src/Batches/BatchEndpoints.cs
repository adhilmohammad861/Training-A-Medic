using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Training.A.Medic.Auth.Api.Data;
using Training.A.Medic.Auth.Api.Models;

namespace Training.A.Medic.Auth.Api.Batches;

public static class BatchEndpoints
{
    public static IEndpointRouteBuilder MapBatchEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/batches")
            .WithTags("Batches")
            .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"));

        // POST /batches
        group.MapPost(
            "/",
            async Task<IResult> (
                [FromBody] CreateBatchRequest body,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(body.Name))
                    return Results.BadRequest(new { message = "Batch name is required." });

                if (string.IsNullOrWhiteSpace(body.TrainingCenterId))
                    return Results.BadRequest(new { message = "Training center is required." });

                var batch = new Batch
                {
                    Name = body.Name.Trim(),
                    TrainingCenterId = body.TrainingCenterId.Trim()
                };

                db.Batches.Add(batch);
                await db.SaveChangesAsync(ct);

                var response = new BatchResponse(batch.Id, batch.Name, batch.TrainingCenterId, batch.Status, 0);
                return Results.Created($"/batches/{batch.Id}", response);
            });

        // GET /batches?page=1&pageSize=10&search=
        group.MapGet(
            "/",
            async Task<IResult> (
                AppDbContext db,
                [FromQuery] int page = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] string? search = null) =>
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var query = db.Batches.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim().ToLower();
                    query = query.Where(b => b.Name.ToLower().Contains(term));
                }

                var totalCount = await query.CountAsync();

                var batches = await query
                    .OrderBy(b => b.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(b => new { b.Id, b.Name, b.TrainingCenterId, b.Status })
                    .ToListAsync();

                // Bulk-load student counts to avoid N+1
                var batchIds = batches.Select(b => b.Id).ToList();
                var countMap = await db.BatchStudents
                    .AsNoTracking()
                    .Where(bs => batchIds.Contains(bs.BatchId))
                    .GroupBy(bs => bs.BatchId)
                    .Select(g => new { BatchId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.BatchId, x => x.Count);

                var items = batches.Select(b => new BatchResponse(
                    b.Id,
                    b.Name,
                    b.TrainingCenterId,
                    b.Status,
                    countMap.TryGetValue(b.Id, out var count) ? count : 0
                )).ToList();

                return Results.Ok(new BatchesListResponse(items, totalCount, page, pageSize));
            });

        // PUT /batches/{id}
        group.MapPut(
            "/{id:guid}",
            async Task<IResult> (
                Guid id,
                [FromBody] UpdateBatchRequest body,
                AppDbContext db,
                CancellationToken ct) =>
            {
                var batch = await db.Batches.FindAsync([id], ct);
                if (batch is null)
                    return Results.NotFound(new { message = "Batch not found." });

                if (!string.IsNullOrWhiteSpace(body.Name))
                {
                    batch.Name = body.Name.Trim();
                    batch.UpdatedUtc = DateTime.UtcNow;
                    await db.SaveChangesAsync(ct);
                }

                var studentCount = await db.BatchStudents
                    .AsNoTracking()
                    .CountAsync(bs => bs.BatchId == id, ct);

                return Results.Ok(new BatchResponse(batch.Id, batch.Name, batch.TrainingCenterId, batch.Status, studentCount));
            });

        // DELETE /batches/{id}  →  soft deactivate
        group.MapDelete(
            "/{id:guid}",
            async Task<IResult> (
                Guid id,
                AppDbContext db,
                CancellationToken ct) =>
            {
                var batch = await db.Batches.FindAsync([id], ct);
                if (batch is null)
                    return Results.NotFound(new { message = "Batch not found." });

                batch.Status = "Inactive";
                batch.UpdatedUtc = DateTime.UtcNow;
                await db.SaveChangesAsync(ct);

                return Results.NoContent();
            });

        // GET /batches/{id}/students
        group.MapGet(
            "/{id:guid}/students",
            async Task<IResult> (
                Guid id,
                AppDbContext db,
                CancellationToken ct) =>
            {
                var batchExists = await db.Batches.AnyAsync(b => b.Id == id, ct);
                if (!batchExists)
                    return Results.NotFound(new { message = "Batch not found." });

                var students = await db.BatchStudents
                    .AsNoTracking()
                    .Where(bs => bs.BatchId == id)
                    .Join(db.Users.AsNoTracking(),
                        bs => bs.StudentId,
                        u => u.Id,
                        (bs, u) => new BatchStudentResponse(u.Id, u.FullName, u.Email ?? string.Empty, u.Status))
                    .ToListAsync(ct);

                return Results.Ok(new BatchStudentsListResponse(students));
            });

        // POST /batches/{id}/students
        group.MapPost(
            "/{id:guid}/students",
            async Task<IResult> (
                Guid id,
                [FromBody] AddStudentsToBatchRequest body,
                AppDbContext db,
                CancellationToken ct) =>
            {
                if (body.StudentIds is null || body.StudentIds.Count == 0)
                    return Results.BadRequest(new { message = "At least one student ID is required." });

                var batch = await db.Batches.FindAsync([id], ct);
                if (batch is null)
                    return Results.NotFound(new { message = "Batch not found." });

                // Validate all submitted IDs exist and have the Student role
                var studentRoleName = "Student";
                var studentRoleId = await db.Roles
                    .AsNoTracking()
                    .Where(r => r.Name == studentRoleName)
                    .Select(r => r.Id)
                    .FirstOrDefaultAsync(ct);

                if (studentRoleId is null)
                    return Results.BadRequest(new { message = "Student role not found." });

                var validStudentIds = await db.UserRoles
                    .AsNoTracking()
                    .Where(ur => ur.RoleId == studentRoleId && body.StudentIds.Contains(ur.UserId))
                    .Select(ur => ur.UserId)
                    .ToListAsync(ct);

                var invalidIds = body.StudentIds.Except(validStudentIds).ToList();
                if (invalidIds.Count > 0)
                    return Results.BadRequest(new { message = $"The following IDs are not valid students: {string.Join(", ", invalidIds)}" });

                // Check for students already assigned to any batch
                var alreadyAssigned = await db.BatchStudents
                    .AsNoTracking()
                    .Where(bs => body.StudentIds.Contains(bs.StudentId))
                    .Select(bs => bs.StudentId)
                    .ToListAsync(ct);

                if (alreadyAssigned.Count > 0)
                    return Results.Conflict(new { message = $"The following students are already assigned to a batch: {string.Join(", ", alreadyAssigned)}" });

                var newEntries = body.StudentIds.Select(sid => new BatchStudent
                {
                    BatchId = id,
                    StudentId = sid
                }).ToList();

                db.BatchStudents.AddRange(newEntries);
                await db.SaveChangesAsync(ct);

                var students = await db.BatchStudents
                    .AsNoTracking()
                    .Where(bs => bs.BatchId == id)
                    .Join(db.Users.AsNoTracking(),
                        bs => bs.StudentId,
                        u => u.Id,
                        (bs, u) => new BatchStudentResponse(u.Id, u.FullName, u.Email ?? string.Empty, u.Status))
                    .ToListAsync(ct);

                return Results.Ok(new BatchStudentsListResponse(students));
            });

        // DELETE /batches/{id}/students/{studentId}
        group.MapDelete(
            "/{id:guid}/students/{studentId}",
            async Task<IResult> (
                Guid id,
                string studentId,
                AppDbContext db,
                CancellationToken ct) =>
            {
                var entry = await db.BatchStudents
                    .FirstOrDefaultAsync(bs => bs.BatchId == id && bs.StudentId == studentId, ct);

                if (entry is null)
                    return Results.NotFound(new { message = "Student is not in this batch." });

                db.BatchStudents.Remove(entry);
                await db.SaveChangesAsync(ct);

                return Results.NoContent();
            });

        return app;
    }
}
