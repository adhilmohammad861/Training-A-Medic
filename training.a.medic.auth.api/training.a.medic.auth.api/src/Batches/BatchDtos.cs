namespace Training.A.Medic.Auth.Api.Batches;

public sealed record CreateBatchRequest(
    string Name,
    string TrainingCenterId);

public sealed record UpdateBatchRequest(
    string? Name);

public sealed record BatchResponse(
    Guid Id,
    string Name,
    string TrainingCenterId,
    string Status,
    int StudentCount);

public sealed record BatchesListResponse(
    IReadOnlyList<BatchResponse> Items,
    int TotalCount,
    int Page,
    int PageSize);

public sealed record AddStudentsToBatchRequest(
    IReadOnlyList<string> StudentIds);

public sealed record BatchStudentResponse(
    string StudentId,
    string? FullName,
    string Email,
    string Status);

public sealed record BatchStudentsListResponse(
    IReadOnlyList<BatchStudentResponse> Items);
