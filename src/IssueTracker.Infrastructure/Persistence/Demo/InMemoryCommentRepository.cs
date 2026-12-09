using IssueTracker.Application.Collaboration;
using IssueTracker.Application.Repositories;

namespace IssueTracker.Infrastructure.Persistence.Demo;

internal sealed class InMemoryCommentRepository : ICommentRepository
{
    private readonly Lock _gate = new();
    private readonly List<CommentData> _comments = [];

    public Task<IReadOnlyList<CommentData>> ListByBugAsync(
        Guid bugId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<CommentData>>(
                _comments.Where(comment => comment.BugId == bugId).ToArray());
        }
    }

    public Task<CommentData?> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            return Task.FromResult(
                _comments.FirstOrDefault(comment => comment.Id == commentId));
        }
    }

    public Task AddAsync(
        CommentData comment,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            _comments.Add(comment);
        }

        return Task.CompletedTask;
    }
}