using IssueTracker.Contracts.Attachments;
using IssueTracker.Contracts.Comments;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Collaboration;

public sealed record CommentData(
    Guid Id,
    Guid BugId,
    UserId AuthorId,
    string Text,
    DateTimeOffset CreatedAt)
{
    internal CommentResponse ToResponse(IReadOnlyList<AttachmentData> attachments) =>
        new(
            Id,
            BugId,
            AuthorId.Value,
            Text,
            CreatedAt,
            attachments.Select(attachment => attachment.ToResponse()).ToArray());
}

public sealed record AttachmentData(
    Guid Id,
    Guid BugId,
    Guid? CommentId,
    string FileName,
    string MediaType,
    long SizeBytes,
    string StorageKey,
    UserId UploadedBy,
    DateTimeOffset UploadedAt)
{
    internal AttachmentResponse ToResponse() =>
        new(
            Id,
            BugId,
            CommentId,
            FileName,
            MediaType,
            SizeBytes,
            UploadedBy.Value,
            UploadedAt);
}