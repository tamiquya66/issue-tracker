using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class BugRepository(AppDbContext dbContext) : IBugRepository
{
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    public async Task<IReadOnlyList<BugData>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var rows = await dbContext.Set<BugRow>()
            .AsNoTracking()
            .Where(b => b.ProjectId == projectId)
            .OrderByDescending(b => b.Number)
            .ToListAsync(cancellationToken);

        return rows.Select(ToData).ToArray();
    }

    public async Task<BugData?> GetByIdAsync(
        Guid bugId,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.Set<BugRow>()
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bugId, cancellationToken);

        return row is null ? null : ToData(row);
    }

    public async Task<BugData> CreateAsync(
        Guid projectId,
        UserId authorId,
        BugReportData report,
        DateTimeOffset createdAt,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        // Lock the project so concurrent reports use the same current key and counter.
        var projects = await dbContext.Set<ProjectRow>()
            .FromSql($"""
                SELECT * FROM projects
                WHERE "Id" = {projectId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var project = projects.SingleOrDefault()
            ?? throw new InvalidOperationException($"Проект {projectId} не найден при генерации номера бага.");

        // A deleted or renamed project can leave reports with the same key prefix.
        var prefix = project.Key + "-";
        var lastUsedNumber = await dbContext.Set<BugRow>()
            .Where(b => b.ProjectId == projectId || b.Key == prefix + b.Number.ToString())
            .MaxAsync(b => (int?)b.Number, cancellationToken) ?? 0;

        var number = Math.Max(project.LastBugNumber, lastUsedNumber) + 1;
        project.LastBugNumber = number;
        var key = string.Create(CultureInfo.InvariantCulture, $"{prefix}{number}");
        var bug = new BugData(Guid.NewGuid(), projectId, number, key, authorId, createdAt, report);

        var row = ToRow(bug);
        dbContext.Set<BugRow>().Add(row);
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return bug;
    }

    public async Task<bool> TryUpdateAsync(
        BugData bug,
        long expectedRevision,
        CancellationToken cancellationToken)
    {
        var planJson = bug.Plan is null ? null : JsonSerializer.Serialize(bug.Plan, JsonOptions);
        var fixJson = bug.CurrentFixAttempt is null ? null : JsonSerializer.Serialize(bug.CurrentFixAttempt, JsonOptions);
        var historyJson = JsonSerializer.Serialize(bug.History, JsonOptions);
        var steps = bug.Report.ReproductionSteps.ToArray();

        var affected = await dbContext.Set<BugRow>()
            .Where(b => b.Id == bug.Id && b.Revision == expectedRevision)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(b => b.AssigneeId, bug.AssigneeId)
                .SetProperty(b => b.UpdatedAt, bug.UpdatedAt)
                .SetProperty(b => b.Status, bug.Status)
                .SetProperty(b => b.Title, bug.Report.Title)
                .SetProperty(b => b.Description, bug.Report.Description)
                .SetProperty(b => b.SoftwareId, bug.Report.SoftwareId)
                .SetProperty(b => b.VersionId, bug.Report.VersionId)
                .SetProperty(b => b.Environment, bug.Report.Environment)
                .SetProperty(b => b.ReproductionSteps, steps)
                .SetProperty(b => b.ExpectedResult, bug.Report.ExpectedResult)
                .SetProperty(b => b.ActualResult, bug.Report.ActualResult)
                .SetProperty(b => b.Severity, bug.Report.Severity)
                .SetProperty(b => b.Plan, planJson)
                .SetProperty(b => b.CurrentFixAttempt, fixJson)
                .SetProperty(b => b.History, historyJson)
                .SetProperty(b => b.Revision, bug.Revision),
                cancellationToken);

        return affected > 0;
    }

    private static BugRow ToRow(BugData bug) =>
        new()
        {
            Id = bug.Id,
            ProjectId = bug.ProjectId,
            Number = bug.Number,
            Key = bug.Key,
            AuthorId = bug.AuthorId,
            AssigneeId = bug.AssigneeId,
            CreatedAt = bug.CreatedAt,
            UpdatedAt = bug.UpdatedAt,
            Status = bug.Status,
            Title = bug.Report.Title,
            Description = bug.Report.Description,
            SoftwareId = bug.Report.SoftwareId,
            VersionId = bug.Report.VersionId,
            Environment = bug.Report.Environment,
            ReproductionSteps = bug.Report.ReproductionSteps.ToArray(),
            ExpectedResult = bug.Report.ExpectedResult,
            ActualResult = bug.Report.ActualResult,
            Severity = bug.Report.Severity,
            Plan = bug.Plan is null ? null : JsonSerializer.Serialize(bug.Plan, JsonOptions),
            CurrentFixAttempt = bug.CurrentFixAttempt is null ? null : JsonSerializer.Serialize(bug.CurrentFixAttempt, JsonOptions),
            History = JsonSerializer.Serialize(bug.History, JsonOptions),
            Revision = bug.Revision
        };

    private static BugData ToData(BugRow row)
    {
        var report = new BugReportData(
            row.Title,
            row.Description,
            row.SoftwareId,
            row.VersionId,
            row.Environment,
            Array.AsReadOnly(row.ReproductionSteps),
            row.ExpectedResult,
            row.ActualResult,
            row.Severity);

        var plan = string.IsNullOrWhiteSpace(row.Plan)
            ? null
            : JsonSerializer.Deserialize<BugPlanData>(row.Plan, JsonOptions);

        var fix = string.IsNullOrWhiteSpace(row.CurrentFixAttempt)
            ? null
            : JsonSerializer.Deserialize<BugFixAttemptData>(row.CurrentFixAttempt, JsonOptions);

        var history = string.IsNullOrWhiteSpace(row.History)
            ? []
            : JsonSerializer.Deserialize<IReadOnlyList<BugHistoryEntry>>(row.History, JsonOptions) ?? [];

        return new BugData(row.Id, row.ProjectId, row.Number, row.Key, row.AuthorId, row.CreatedAt, report)
        {
            Status = row.Status,
            AssigneeId = row.AssigneeId,
            UpdatedAt = row.UpdatedAt,
            Plan = plan,
            CurrentFixAttempt = fix,
            History = history,
            Revision = row.Revision
        };
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new UserIdJsonConverter());
        return options;
    }

    private sealed class UserIdJsonConverter : JsonConverter<UserId>
    {
        public override UserId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var guid = reader.GetGuid();
            return guid == Guid.Empty ? default : UserId.Create(guid).Value;
        }

        public override void Write(Utf8JsonWriter writer, UserId value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Value);
        }
    }
}
