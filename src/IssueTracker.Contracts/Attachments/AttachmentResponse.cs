namespace IssueTracker.Contracts.Attachments;

public sealed record AttachmentResponse(
    Guid Id,
    Guid BugId,
    Guid? CommentId,
    string FileName,
    string MediaType,
    long SizeBytes,
    Guid UploadedBy,
    DateTimeOffset UploadedAt);