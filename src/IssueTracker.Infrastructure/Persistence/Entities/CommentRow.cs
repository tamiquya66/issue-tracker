using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Entities;

public sealed class CommentRow
{
    public Guid Id { get; set; }
    public Guid BugId { get; set; }
    public UserId AuthorId { get; set; }
    public string Text { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
}