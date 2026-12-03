using CSharpFunctionalExtensions;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Attachments.Queries.DownloadAttachment;

public sealed class DownloadAttachmentHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IAttachmentRepository attachments,
    IFileStorage files)
    : IQueryHandler<AttachmentFile, DownloadAttachmentQuery>
{
    public async Task<Result<AttachmentFile, Error>> Handle(
        DownloadAttachmentQuery query,
        CancellationToken cancellationToken)
    {
        var attachment = await attachments.GetByIdAsync(
            query.AttachmentId,
            cancellationToken);

        if (attachment is null)
        {
            return CollaborationErrors.AttachmentNotFound();
        }

        var access = await BugAccess.LoadAsync(
            bugs,
            projects,
            attachment.BugId,
            query.UserId,
            cancellationToken);

        if (access.IsFailure)
        {
            return CollaborationErrors.AttachmentNotFound();
        }

        var content = await files.GetAsync(
            attachment.StorageKey,
            cancellationToken);

        if (content is null)
        {
            return CollaborationErrors.AttachmentNotFound();
        }

        return new AttachmentFile(
            attachment.FileName,
            attachment.MediaType,
            content);
    }
}