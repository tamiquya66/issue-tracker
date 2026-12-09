using IssueTracker.Application.Collaboration;

namespace IssueTracker.Application.Repositories;

public interface ICommentRepository
{
    Task<IReadOnlyList<CommentData>> ListByBugAsync(
        Guid bugId,
        CancellationToken cancellationToken);

    Task<CommentData?> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken);

    Task AddAsync(
        CommentData comment,
        CancellationToken cancellationToken);
}