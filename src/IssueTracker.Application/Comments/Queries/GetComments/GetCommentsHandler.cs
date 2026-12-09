using CSharpFunctionalExtensions;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Comments;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Comments.Queries.GetComments;

public sealed class GetCommentsHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    ICommentRepository comments,
    IAttachmentRepository attachments)
    : IQueryHandler<IReadOnlyList<CommentResponse>, GetCommentsQuery>
{
    public async Task<Result<IReadOnlyList<CommentResponse>, Error>> Handle(
        GetCommentsQuery query,
        CancellationToken cancellationToken)
    {
        var access = await BugAccess.LoadAsync(
            bugs,
            projects,
            query.BugId,
            query.UserId,
            cancellationToken);

        if (access.IsFailure)
        {
            return access.Error;
        }

        var commentList = await comments.ListByBugAsync(
            query.BugId,
            cancellationToken);

        var attachmentList = await attachments.ListByBugAsync(
            query.BugId,
            cancellationToken);

        var byComment = attachmentList
            .Where(attachment => attachment.CommentId is not null)
            .ToLookup(attachment => attachment.CommentId!.Value);

        IReadOnlyList<CommentResponse> response = commentList
            .OrderBy(comment => comment.CreatedAt)
            .Select(comment => comment.ToResponse(byComment[comment.Id].ToArray()))
            .ToArray();

        return Result.Success<IReadOnlyList<CommentResponse>, Error>(response);
    }
}