namespace IssueTracker.Contracts.Bugs;

public sealed record BugResponse(
    Guid Id,
    Guid ProjectId,
    int Number,
    string Key,
    string Title,
    string Description,
    Guid SoftwareId,
    Guid VersionId,
    string? Environment,
    IReadOnlyList<string> ReproductionSteps,
    string ExpectedResult,
    string ActualResult,
    string Severity,
    string Status,
    Guid AuthorId,
    Guid? AssigneeId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    BugPlanResponse? Plan,
    BugFixAttemptResponse? CurrentFixAttempt,
    IReadOnlyList<string> AvailableActions,
    IReadOnlyList<BugHistoryEntryResponse> History);

public sealed record BugPlanResponse(
    string Priority,
    DateOnly? PlannedStart,
    DateOnly? Deadline,
    Guid? TargetVersionId,
    string? Reason);

public sealed record BugFixAttemptResponse(
    Guid Id,
    Guid AuthorId,
    Guid VersionId,
    string Description,
    IReadOnlyList<string> Links,
    DateTimeOffset CreatedAt);

public sealed record BugHistoryEntryResponse(
    string Action,
    Guid ActorId,
    DateTimeOffset OccurredAt,
    IReadOnlyList<BugFieldChangeResponse> Changes);

public sealed record BugFieldChangeResponse(string Field, object? Before, object? After);
