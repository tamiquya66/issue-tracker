using IssueTracker.Application.Collaboration;
using IssueTracker.Application.Repositories;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class CommentRepository(AppDbContext dbContext) : ICommentRepository
{
    public async Task<IReadOnlyList<CommentData>> ListByBugAsync(
        Guid bugId,
        CancellationToken cancellationToken)
    {
        var rows = await dbContext.Set<CommentRow>()
            .AsNoTracking()
            .Where(c => c.BugId == bugId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        return rows
            .Select(c => new CommentData(c.Id, c.BugId, c.AuthorId, c.Text, c.CreatedAt))
            .ToArray();
    }

    public async Task<CommentData?> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.Set<CommentRow>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == commentId, cancellationToken);

        return row is null
            ? null
            : new CommentData(row.Id, row.BugId, row.AuthorId, row.Text, row.CreatedAt);
    }

    public async Task AddAsync(
        CommentData comment,
        CancellationToken cancellationToken)
    {
        var row = new CommentRow
        {
            Id = comment.Id,
            BugId = comment.BugId,
            AuthorId = comment.AuthorId,
            Text = comment.Text,
            CreatedAt = comment.CreatedAt
        };

        dbContext.Set<CommentRow>().Add(row);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}