using TrainingAMedic.Exam.Api.Models;

namespace TrainingAMedic.Exam.Api.DTOs;

public record CreateAssignmentRequest(
    Guid TestId,
    Guid? StudentId,
    Guid? BatchId,
    DateTime StartDate,
    DateTime EndDate
);

public record StudentDto(Guid Id, string Name, string Email);

public record BatchDto(Guid Id, string Name);

public record AssignmentSummaryDto(
    Guid Id,
    Guid TestId,
    string TestTitle,
    Guid? StudentId,
    string? StudentName,
    Guid? BatchId,
    string? BatchName,
    DateTime StartDate,
    DateTime EndDate,
    AssignmentStatus Status,
    DateTime CreatedAt
);

public record TestQuestionDto(
    Guid Id,
    string Text,
    string Topic,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    int TimerSeconds
);

public record AssignmentQuestionsDto(
    Guid AssignmentId,
    string TestTitle,
    DateTime EndDate,
    List<TestQuestionDto> Questions
);

public record SubmitAnswerRequest(
    Guid QuestionId,
    string SelectedOption,
    int TimeTakenSeconds
);

public record LogViolationRequest(
    string Type
);

public record CompleteAssignmentRequest(
    List<SubmitAnswerRequest> Answers,
    List<string> Violations
);

public record AnswerDto(
    Guid QuestionId,
    string QuestionText,
    string SelectedOption,
    int TimeTakenSeconds,
    DateTime AnsweredAt
);

public record ViolationDto(
    Guid Id,
    string Type,
    DateTime OccurredAt
);

public record AssignmentMonitorDto(
    Guid Id,
    string TestTitle,
    string? StudentName,
    string? BatchName,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    int ViolationCount,
    DateTime? SubmittedAt
);
