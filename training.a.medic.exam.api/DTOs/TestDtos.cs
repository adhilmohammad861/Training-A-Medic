using TrainingAMedic.Exam.Api.Models;

namespace TrainingAMedic.Exam.Api.DTOs;

// ---- Request DTOs ----

public record CreateTestRequest(
    string Title,
    string Description,
    List<Guid>? QuestionIds  // ordered list of question IDs
);

public record UpdateTestRequest(
    string Title,
    string Description,
    TestStatus Status,
    List<Guid>? QuestionIds
);

// ---- Response DTOs ----

public record QuestionDto(
    Guid Id,
    string Text,
    string Topic,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    int TimerSeconds
);

public record TestSummaryDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    int QuestionCount,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record TestDetailDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<QuestionDto> Questions
);

public record PagedResult<T>(
    List<T> Items,
    int Page,
    int PageSize,
    int TotalCount
);

public record QuestionBankDto(
    Guid Id,
    string Text,
    string Topic,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string CorrectAnswer,
    int TimerSeconds
);
