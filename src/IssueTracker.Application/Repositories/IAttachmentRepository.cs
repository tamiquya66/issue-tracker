using IssueTracker.Application.Collaboration;

namespace IssueTracker.Application.Repositories;

public interface IAttachmentRepository
{
    Task<IReadOnlyList<AttachmentData>> ListByBugAsync(
        Guid bugId,
        CancellationToken cancellationToken);

    Task<AttachmentData?> GetByIdAsync(
        Guid attachmentId,
        CancellationToken cancellationToken);

    Task AddAsync(
        AttachmentData attachment,
        CancellationToken cancellationToken);
}