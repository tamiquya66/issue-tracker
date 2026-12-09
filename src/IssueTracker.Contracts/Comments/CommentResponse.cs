using IssueTracker.Contracts.Attachments;

namespace IssueTracker.Contracts.Comments;

public sealed record CommentResponse(
    Guid Id,
    Guid BugId,
    Guid AuthorId,
    string Text,
    DateTimeOffset CreatedAt,
    IReadOnlyList<AttachmentResponse> Attachments);