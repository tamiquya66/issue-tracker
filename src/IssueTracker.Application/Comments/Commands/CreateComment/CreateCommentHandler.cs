using CSharpFunctionalExtensions;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Collaboration;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Comments;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Comments.Commands.CreateComment;

public sealed class CreateCommentHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    ICommentRepository comments,
    IDateTimeProvider clock)
    : ICommandHandler<CommentResponse, CreateCommentCommand>
{
    public async Task<Result<CommentResponse, Error>> Handle(
        CreateCommentCommand command,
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

        var comment = new CommentData(
            Guid.NewGuid(),
            command.BugId,
            command.UserId,
            command.Text!.Trim(),
            clock.UtcNow);

        await comments.AddAsync(comment, cancellationToken);

        return comment.ToResponse([]);
    }
}