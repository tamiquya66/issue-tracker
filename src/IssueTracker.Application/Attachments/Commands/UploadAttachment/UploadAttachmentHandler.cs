using CSharpFunctionalExtensions;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Collaboration;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Attachments;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Attachments.Commands.UploadAttachment;

public sealed class UploadAttachmentHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    ICommentRepository comments,
    IAttachmentRepository attachments,
    IFileStorage files,
    IDateTimeProvider clock)
    : ICommandHandler<AttachmentResponse, UploadAttachmentCommand>
{
    public async Task<Result<AttachmentResponse, Error>> Handle(
        UploadAttachmentCommand command,
        CancellationToken cancellationToken)
    {
        var access = await BugAccess.LoadAsync(
            bugs,
            projects,
            command.BugId,
            command.UserId,
            cancellationToken);

        if (access.IsFailure)
        {
            return access.Error;
        }

        if (command.CommentId is { } commentId)
        {
            var comment = await comments.GetByIdAsync(
                commentId,
                cancellationToken);

            if (comment is null || comment.BugId != command.BugId)
            {
                return CollaborationErrors.CommentNotFound();
            }

            if (comment.AuthorId != command.UserId)
            {
                return CollaborationErrors.CommentAuthorRequired();
            }
        }

        if (!CollaborationLimits.TryGetMediaType(command.FileName, out var mediaType))
        {
            return CommonErrors.Validation(
                "attachment.type.invalid",
                "Недопустимый тип файла",
                "file");
        }

        var key = await files.PutAsync(command.Content, cancellationToken);

        var attachment = new AttachmentData(
            Guid.NewGuid(),
            command.BugId,
            command.CommentId,
            command.FileName,
            mediaType,
            command.SizeBytes,
            key,
            command.UserId,
            clock.UtcNow);

        await attachments.AddAsync(attachment, cancellationToken);

        return attachment.ToResponse();
    }
}