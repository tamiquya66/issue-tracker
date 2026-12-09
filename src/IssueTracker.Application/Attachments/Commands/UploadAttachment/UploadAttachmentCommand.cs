using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Attachments.Commands.UploadAttachment;

public sealed record UploadAttachmentCommand(
    UserId UserId,
    Guid BugId,
    Guid? CommentId,
    string FileName,
    long SizeBytes,
    Stream Content) : ICommandValidation;