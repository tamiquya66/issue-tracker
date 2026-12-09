using IssueTracker.Application.Collaboration;
using IssueTracker.Application.Repositories;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class AttachmentRepository(AppDbContext dbContext) : IAttachmentRepository
{
    public async Task<IReadOnlyList<AttachmentData>> ListByBugAsync(
        Guid bugId,
        CancellationToken cancellationToken)
    {
        var rows = await dbContext.Set<AttachmentRow>()
            .AsNoTracking()
            .Where(a => a.BugId == bugId)
            .OrderBy(a => a.UploadedAt)
            .ToListAsync(cancellationToken);

        return rows
            .Select(a => new AttachmentData(
                a.Id, a.BugId, a.CommentId, a.FileName, a.MediaType,
                a.SizeBytes, a.StorageKey, a.UploadedBy, a.UploadedAt))
            .ToArray();
    }

    public async Task<AttachmentData?> GetByIdAsync(
        Guid attachmentId,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.Set<AttachmentRow>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == attachmentId, cancellationToken);

        return row is null
            ? null
            : new AttachmentData(
                row.Id, row.BugId, row.CommentId, row.FileName, row.MediaType,
                row.SizeBytes, row.StorageKey, row.UploadedBy, row.UploadedAt);
    }

    public async Task AddAsync(
        AttachmentData attachment,
        CancellationToken cancellationToken)
    {
        var row = new AttachmentRow
        {
            Id = attachment.Id,
            BugId = attachment.BugId,
            CommentId = attachment.CommentId,
            FileName = attachment.FileName,
            MediaType = attachment.MediaType,
            SizeBytes = attachment.SizeBytes,
            StorageKey = attachment.StorageKey,
            UploadedBy = attachment.UploadedBy,
            UploadedAt = attachment.UploadedAt
        };

        dbContext.Set<AttachmentRow>().Add(row);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
