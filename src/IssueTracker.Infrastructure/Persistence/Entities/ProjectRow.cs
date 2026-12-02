namespace IssueTracker.Infrastructure.Persistence.Entities;

internal sealed class ProjectRow
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Key { get; set; } = null!;
    public string? Description { get; set; }
    public int LastBugNumber { get; set; }
}
