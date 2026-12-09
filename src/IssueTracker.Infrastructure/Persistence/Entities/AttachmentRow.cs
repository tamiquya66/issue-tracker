using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Entities;

public sealed class AttachmentRow
{
    public Guid Id { get; set; }
    public Guid BugId { get; set; }
    public Guid? CommentId { get; set; }
    public string FileName { get; set; } = null!;
    public string MediaType { get; set; } = null!;
    public long SizeBytes { get; set; }
    public string StorageKey { get; set; } = null!;
    public UserId UploadedBy { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
}