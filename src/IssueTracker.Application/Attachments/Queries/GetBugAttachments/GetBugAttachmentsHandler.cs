using CSharpFunctionalExtensions;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Attachments;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Attachments.Queries.GetBugAttachments;

public sealed class GetBugAttachmentsHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IAttachmentRepository attachments)
    : IQueryHandler<IReadOnlyList<AttachmentResponse>, GetBugAttachmentsQuery>
{
    public async Task<Result<IReadOnlyList<AttachmentResponse>, Error>> Handle(
        GetBugAttachmentsQuery query,
        CancellationToken cancellationToken)
    {
        var access = await BugAccess.LoadAsync(
            bugs, projects, query.BugId, query.UserId, cancellationToken);
        if (access.IsFailure)
        {
            return access.Error;
        }

        var files = await attachments.ListByBugAsync(query.BugId, cancellationToken);
        var response = files.Where(file => file.CommentId is null)
            .Select(file => file.ToResponse())
            .ToArray();
        return Result.Success<IReadOnlyList<AttachmentResponse>, Error>(response);
    }
}
