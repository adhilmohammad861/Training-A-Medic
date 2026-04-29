using training.a.medic.exam.api.src.dtos;

namespace training.a.medic.exam.api.src.validators;

public static class QuestionQueryValidator
{
    private static readonly string[] ValidDifficulties = ["easy", "medium", "hard"];

    public static (bool IsValid, string? ErrorMessage) Validate(QuestionQueryParams queryParams)
    {
        if (queryParams.PageNumber < 1)
            return (false, "PageNumber must be greater than 0.");

        if (queryParams.PageSize < 1 || queryParams.PageSize > 100)
            return (false, "PageSize must be between 1 and 100.");

        if (!string.IsNullOrWhiteSpace(queryParams.Difficulty) &&
            !ValidDifficulties.Contains(queryParams.Difficulty.ToLower()))
            return (false, $"Difficulty must be one of: {string.Join(", ", ValidDifficulties)}.");

        return (true, null);
    }
}
