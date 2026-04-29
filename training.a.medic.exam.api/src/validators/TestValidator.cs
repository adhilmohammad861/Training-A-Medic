using training.a.medic.exam.api.src.dtos;

namespace training.a.medic.exam.api.src.validators;

public static class TestValidator
{
    private static readonly HashSet<string> ValidStatuses = new() { "draft", "published" };

    public static (bool isValid, string? errorMessage) ValidateCreate(CreateTestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return (false, "Title is required.");

        if (dto.Title.Length > 500)
            return (false, "Title must not exceed 500 characters.");

        if (dto.Description.Length > 2000)
            return (false, "Description must not exceed 2000 characters.");

        if (dto.TrainingCenterId == Guid.Empty)
            return (false, "TrainingCenterId is required.");

        if (dto.QuestionIds == null || dto.QuestionIds.Count == 0)
            return (false, "At least one question must be selected.");

        return (true, null);
    }

    public static (bool isValid, string? errorMessage) ValidateUpdate(UpdateTestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return (false, "Title is required.");

        if (dto.Title.Length > 500)
            return (false, "Title must not exceed 500 characters.");

        if (dto.Description.Length > 2000)
            return (false, "Description must not exceed 2000 characters.");

        if (!string.IsNullOrWhiteSpace(dto.Status) && !ValidStatuses.Contains(dto.Status.ToLower()))
            return (false, $"Status must be one of: {string.Join(", ", ValidStatuses)}.");

        if (dto.QuestionIds == null || dto.QuestionIds.Count == 0)
            return (false, "At least one question must be selected.");

        return (true, null);
    }

    public static (bool isValid, string? errorMessage) ValidateQuery(TestQueryParams queryParams)
    {
        if (queryParams.PageNumber < 1)
            return (false, "PageNumber must be at least 1.");

        if (queryParams.PageSize < 1 || queryParams.PageSize > 100)
            return (false, "PageSize must be between 1 and 100.");

        if (!string.IsNullOrWhiteSpace(queryParams.Status) && !ValidStatuses.Contains(queryParams.Status.ToLower()))
            return (false, $"Status filter must be one of: {string.Join(", ", ValidStatuses)}.");

        return (true, null);
    }
}
