using System.Globalization;
using System.Text.Json;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

internal sealed class BugRepository(AppDbContext dbContext) : IBugRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<BugData>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var rows = await dbContext.Bugs.AsNoTracking().Where(bug => bug.ProjectId == projectId)
            .ToListAsync(cancellationToken);
        return rows.ConvertAll(ToData);
    }

    public async Task<BugData?> GetByIdAsync(Guid bugId, CancellationToken cancellationToken)
    {
        var row = await dbContext.Bugs.AsNoTracking().SingleOrDefaultAsync(bug => bug.Id == bugId, cancellationToken);
        return row is null ? null : ToData(row);
    }

    public async Task<BugData?> CreateAsync(
        Guid projectId, UserId authorId, BugReportData report,
        DateTimeOffset createdAt, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var projects = await dbContext.Projects.FromSqlInterpolated(
                $"SELECT * FROM projects WHERE id = {projectId} FOR UPDATE")
            .ToListAsync(cancellationToken);
        var project = projects.SingleOrDefault();
        if (project is null)
        {
            return null;
        }

        var number = ++project.LastBugNumber;
        var row = new BugRow
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Number = number,
            Key = string.Create(CultureInfo.InvariantCulture, $"{project.Key}-{number}"),
            AuthorId = authorId,
            CreatedAt = createdAt,
            Status = BugStatus.New
        };
        ApplyReport(row, report);
        dbContext.Bugs.Add(row);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ToData(row);
    }

    public async Task<bool> TryUpdateAsync(BugData bug, long expectedRevision, CancellationToken cancellationToken)
    {
        var row = await dbContext.Bugs.SingleOrDefaultAsync(row => row.Id == bug.Id, cancellationToken);
        if (row is null || row.Revision != expectedRevision)
        {
            return false;
        }

        ApplyReport(row, bug.Report);
        row.Status = bug.Status;
        row.AssigneeId = bug.AssigneeId;
        row.UpdatedAt = bug.UpdatedAt;
        row.Plan = bug.Plan is null ? null : JsonSerializer.Serialize(bug.Plan, JsonOptions);
        row.CurrentFixAttempt = bug.CurrentFixAttempt is { } fix
            ? JsonSerializer.Serialize(new StoredFix(fix.Id, fix.AuthorId.Value, fix.VersionId, fix.Description,
                fix.Links, fix.CreatedAt), JsonOptions)
            : null;
        row.History = JsonSerializer.Serialize(
            bug.History.Select(entry => new StoredHistory(entry.Action, entry.ActorId.Value, entry.OccurredAt, entry.Changes)),
            JsonOptions);
        row.Revision = bug.Revision;
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            dbContext.Entry(row).State = EntityState.Detached;
            return false;
        }
    }

    private static void ApplyReport(BugRow row, BugReportData report)
    {
        row.Title = report.Title;
        row.Description = report.Description;
        row.SoftwareId = report.SoftwareId;
        row.VersionId = report.VersionId;
        row.Environment = report.Environment;
        row.ReproductionSteps = report.ReproductionSteps.ToArray();
        row.ExpectedResult = report.ExpectedResult;
        row.ActualResult = report.ActualResult;
        row.Severity = report.Severity;
    }

    private static BugData ToData(BugRow row)
    {
        var report = new BugReportData(row.Title, row.Description, row.SoftwareId, row.VersionId, row.Environment,
            Array.AsReadOnly(row.ReproductionSteps), row.ExpectedResult, row.ActualResult, row.Severity);
        var fix = row.CurrentFixAttempt is null
            ? null
            : JsonSerializer.Deserialize<StoredFix>(row.CurrentFixAttempt, JsonOptions);
        var history = JsonSerializer.Deserialize<StoredHistory[]>(row.History, JsonOptions) ?? [];
        return new BugData(row.Id, row.ProjectId, row.Number, row.Key, row.AuthorId, row.CreatedAt, report)
        {
            Status = row.Status,
            AssigneeId = row.AssigneeId,
            UpdatedAt = row.UpdatedAt,
            Plan = row.Plan is null ? null : JsonSerializer.Deserialize<BugPlanData>(row.Plan, JsonOptions),
            CurrentFixAttempt = fix is null
                ? null
                : new BugFixAttemptData(fix.Id, UserId.Create(fix.AuthorId).Value, fix.VersionId,
                    fix.Description, fix.Links, fix.CreatedAt),
            History = Array.AsReadOnly(history.Select(entry =>
                new BugHistoryEntry(entry.Action, UserId.Create(entry.ActorId).Value, entry.OccurredAt, entry.Changes)).ToArray()),
            Revision = row.Revision
        };
    }

    private sealed record StoredFix(
        Guid Id, Guid AuthorId, Guid VersionId, string Description, IReadOnlyList<string> Links, DateTimeOffset CreatedAt);

    private sealed record StoredHistory(
        string Action, Guid ActorId, DateTimeOffset OccurredAt, IReadOnlyList<BugFieldChange> Changes);
}
