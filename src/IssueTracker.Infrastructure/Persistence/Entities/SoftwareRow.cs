namespace IssueTracker.Infrastructure.Persistence.Entities;

internal sealed class SoftwareRow
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = null!;
}

internal sealed class SoftwareVersionRow
{
    public Guid Id { get; set; }
    public Guid SoftwareId { get; set; }
    public string Number { get; set; } = null!;
}
