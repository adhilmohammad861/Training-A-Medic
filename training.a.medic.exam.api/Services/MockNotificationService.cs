namespace TrainingAMedic.Exam.Api.Services;

/// <summary>
/// Sprint 1 mock for the SNS-backed notification system.
/// When a test is assigned, this simulates publishing an "AssignmentCreated" event
/// that would trigger an email/push notification to the student.
///
/// In Sprint 2, replace this with a real SNS publish via Yasin Muhammad's SNS configuration.
/// </summary>
public static class MockNotificationService
{
    public static void NotifyStudent(
        Guid? studentId,
        Guid? batchId,
        string testTitle,
        DateTime startDate,
        DateTime endDate)
    {
        var target = studentId.HasValue
            ? $"student {studentId}"
            : $"all students in batch {batchId}";

        // In production: await snsService.PublishAsync("AssignmentCreated", payload)
        Console.WriteLine(
            $"[MOCK SNS] AssignmentCreated event published — " +
            $"Notifying {target}: " +
            $"Test '{testTitle}' available from {startDate:yyyy-MM-dd HH:mm} UTC " +
            $"to {endDate:yyyy-MM-dd HH:mm} UTC."
        );
    }
}
