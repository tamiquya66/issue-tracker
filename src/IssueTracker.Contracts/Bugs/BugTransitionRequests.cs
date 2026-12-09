namespace IssueTracker.Contracts.Bugs;

public sealed record PlanBugRequest(
    string Priority,
    DateOnly? PlannedStart,
    DateOnly? Deadline,
    Guid? TargetVersionId,
    string? Reason);

public sealed record RejectBugRequest(string Reason);

public sealed record RequestClarificationRequest(string Question);

public sealed record AnswerClarificationRequest(string Answer);

public sealed record MarkBugFixedRequest(
    Guid VersionId,
    string Description,
    IReadOnlyList<string>? Links);

public sealed record ReturnBugForReworkRequest(string Reason);