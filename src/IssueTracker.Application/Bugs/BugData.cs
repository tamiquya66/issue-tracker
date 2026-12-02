using IssueTracker.Contracts.Bugs;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Bugs;

public sealed record BugReportData(
    string Title,
    string Description,
    Guid SoftwareId,
    Guid VersionId,
    string? Environment,
    IReadOnlyList<string> ReproductionSteps,
    string ExpectedResult,
    string ActualResult,
    string Severity)
{
    internal static BugReportData FromRequest(BugReportRequest request) =>
        new(
            request.Title!.Trim(),
            request.Description!.Trim(),
            request.SoftwareId,
            request.VersionId,
            string.IsNullOrWhiteSpace(request.Environment) ? null : request.Environment.Trim(),
            Array.AsReadOnly(request.ReproductionSteps!.Select(step => step!.Trim()).ToArray()),
            request.ExpectedResult!.Trim(),
            request.ActualResult!.Trim(),
            request.Severity!.Trim());

    internal IReadOnlyList<BugFieldChange> ChangesTo(BugReportData updated)
    {
        var changes = new List<BugFieldChange>();
        AddChange(changes, "title", Title, updated.Title);
        AddChange(changes, "description", Description, updated.Description);
        AddChange(changes, "software_id", SoftwareId, updated.SoftwareId);
        AddChange(changes, "version_id", VersionId, updated.VersionId);
        AddChange(changes, "environment", Environment, updated.Environment);
        if (!ReproductionSteps.SequenceEqual(updated.ReproductionSteps, StringComparer.Ordinal))
        {
            changes.Add(new("reproduction_steps", ReproductionSteps, updated.ReproductionSteps));
        }

        AddChange(changes, "expected_result", ExpectedResult, updated.ExpectedResult);
        AddChange(changes, "actual_result", ActualResult, updated.ActualResult);
        AddChange(changes, "severity", Severity, updated.Severity);
        return changes.AsReadOnly();
    }

    private static void AddChange<T>(List<BugFieldChange> changes, string field, T before, T after)
    {
        if (!EqualityComparer<T>.Default.Equals(before, after))
        {
            changes.Add(new(field, before, after));
        }
    }
}

public sealed record BugData(
    Guid Id,
    Guid ProjectId,
    int Number,
    string Key,
    UserId AuthorId,
    DateTimeOffset CreatedAt,
    BugReportData Report)
{
    public BugStatus Status { get; init; } = BugStatus.New;
    public UserId? AssigneeId { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
    public BugPlanData? Plan { get; init; }
    public BugFixAttemptData? CurrentFixAttempt { get; init; }
    public IReadOnlyList<BugHistoryEntry> History { get; init; } = [];
    public long Revision { get; init; }

    internal BugSummaryResponse ToSummary() =>
        new(Id, Number, Key, Report.Title, BugStatusNames.Format(Status), Report.Severity,
            Report.SoftwareId, Report.VersionId, AssigneeId?.Value, CreatedAt);

    internal BugResponse ToResponse(IReadOnlyList<string> actions)
    {
        var plan = Plan is null
            ? null
            : new BugPlanResponse(Plan.Priority, Plan.PlannedStart, Plan.Deadline, Plan.TargetVersionId, Plan.Reason);
        var fix = CurrentFixAttempt is null
            ? null
            : new BugFixAttemptResponse(CurrentFixAttempt.Id, CurrentFixAttempt.AuthorId.Value,
                CurrentFixAttempt.VersionId, CurrentFixAttempt.Description, CurrentFixAttempt.Links,
                CurrentFixAttempt.CreatedAt);
        var history = History.Select(entry =>
            new BugHistoryEntryResponse(entry.Action, entry.ActorId.Value, entry.OccurredAt,
                entry.Changes.Select(change => new BugFieldChangeResponse(change.Field, change.Before, change.After)).ToArray()))
            .ToArray();

        return new BugResponse(Id, ProjectId, Number, Key, Report.Title, Report.Description,
            Report.SoftwareId, Report.VersionId, Report.Environment, Report.ReproductionSteps,
            Report.ExpectedResult, Report.ActualResult, Report.Severity, BugStatusNames.Format(Status),
            AuthorId.Value, AssigneeId?.Value, CreatedAt, UpdatedAt, plan, fix, actions, history);
    }
}

public sealed record BugPlanData(
    string Priority, DateOnly? PlannedStart, DateOnly? Deadline, Guid? TargetVersionId, string? Reason);

public sealed record BugFixAttemptData(
    Guid Id, UserId AuthorId, Guid VersionId, string Description, IReadOnlyList<string> Links, DateTimeOffset CreatedAt);

public sealed record BugHistoryEntry(
    string Action, UserId ActorId, DateTimeOffset OccurredAt, IReadOnlyList<BugFieldChange> Changes);

public sealed record BugFieldChange(string Field, object? Before, object? After);
