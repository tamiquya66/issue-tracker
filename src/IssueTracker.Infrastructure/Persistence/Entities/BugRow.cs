using IssueTracker.Application.Bugs;
using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Entities;

internal sealed class BugRow
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public int Number { get; set; }
    public string Key { get; set; } = null!;
    public UserId AuthorId { get; set; }
    public UserId? AssigneeId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public BugStatus Status { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid SoftwareId { get; set; }
    public Guid VersionId { get; set; }
    public string? Environment { get; set; }
    public string[] ReproductionSteps { get; set; } = [];
    public string ExpectedResult { get; set; } = null!;
    public string ActualResult { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string? Plan { get; set; }
    public string? CurrentFixAttempt { get; set; }
    public string History { get; set; } = "[]";
    public long Revision { get; set; }
}
