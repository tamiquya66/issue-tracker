using IssueTracker.Application.Collaboration;
using IssueTracker.Application.Repositories;

namespace IssueTracker.Infrastructure.Persistence.Demo;

internal sealed class InMemoryAttachmentRepository : IAttachmentRepository
{
    private readonly Lock _gate = new();
    private readonly List<AttachmentData> _attachments = [];

    public Task<IReadOnlyList<AttachmentData>> ListByBugAsync(
        Guid bugId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<AttachmentData>>(
                _attachments
                    .Where(attachment => attachment.BugId == bugId)
                    .OrderBy(attachment => attachment.UploadedAt)
                    .ToArray());
        }
    }

    public Task<AttachmentData?> GetByIdAsync(
        Guid attachmentId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            return Task.FromResult(
                _attachments.FirstOrDefault(attachment => attachment.Id == attachmentId));
        }
    }

    public Task AddAsync(
        AttachmentData attachment,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            _attachments.Add(attachment);
        }

        return Task.CompletedTask;
    }
}