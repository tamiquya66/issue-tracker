using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Entities;

public enum InvitationStatus
{
    Pending,
    Accepted,
    Declined
}

public sealed class ProjectInvitationRow
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public UserId InviterId { get; set; }
    public UserId InviteeId { get; set; }
    public string[] Roles { get; set; } = [];
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RespondedAt { get; set; }
}