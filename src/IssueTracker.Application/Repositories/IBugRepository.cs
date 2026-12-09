using IssueTracker.Application.Bugs;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public interface IBugRepository
{
    Task<IReadOnlyList<BugData>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken);

    Task<BugData?> GetByIdAsync(Guid bugId, CancellationToken cancellationToken);

    // Allocate a project-local number and insert the report atomically.
    Task<BugData> CreateAsync(
        Guid projectId, string projectKey, UserId authorId, BugReportData report,
        DateTimeOffset createdAt, CancellationToken cancellationToken);

    Task<bool> TryUpdateAsync(BugData bug, long expectedRevision, CancellationToken cancellationToken);
}
