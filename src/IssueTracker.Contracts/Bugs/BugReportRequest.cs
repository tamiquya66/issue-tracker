namespace IssueTracker.Contracts.Bugs;

public sealed record BugReportRequest(
    string? Title,
    string? Description,
    Guid SoftwareId,
    Guid VersionId,
    string? Environment,
    IReadOnlyList<string?>? ReproductionSteps,
    string? ExpectedResult,
    string? ActualResult,
    string? Severity);
