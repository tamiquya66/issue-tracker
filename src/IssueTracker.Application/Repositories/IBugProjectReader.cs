using IssueTracker.Application.Projects;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public interface IBugProjectReader
{
    Task<ProjectMembership?> GetMembershipAsync(Guid projectId, UserId userId, CancellationToken cancellationToken);

    Task<bool> ContainsSoftwareAsync(Guid projectId, Guid softwareId, CancellationToken cancellationToken);

    Task<bool> ContainsVersionAsync(Guid softwareId, Guid versionId, CancellationToken cancellationToken);
}
