using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Entities;

internal sealed class ProjectMemberRow
{
    public Guid ProjectId { get; set; }
    public UserId UserId { get; set; }
    public string[] Roles { get; set; } = [];
    public bool IsActive { get; set; } = true;
}
