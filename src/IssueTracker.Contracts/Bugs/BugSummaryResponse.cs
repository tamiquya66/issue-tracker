namespace IssueTracker.Contracts.Bugs;

public sealed record BugSummaryResponse(
    Guid Id,
    int Number,
    string Key,
    string Title,
    string Status,
    string Severity,
    Guid SoftwareId,
    Guid VersionId,
    Guid? AssigneeId,
    DateTimeOffset CreatedAt);

public sealed record GetBugsResponse(
    IReadOnlyList<BugSummaryResponse> Items,
    int Total,
    int Page,
    int PageSize);
