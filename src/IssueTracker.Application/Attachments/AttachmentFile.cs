namespace IssueTracker.Application.Attachments;

public sealed record AttachmentFile(
    string FileName,
    string MediaType,
    Stream Content);