using IssueTracker.Application.Projects;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public interface IProjectRepository
{
    Task<IReadOnlyList<ProjectMembership>> ListForUserAsync(
        UserId userId,
        CancellationToken cancellationToken);

    Task<ProjectMembership?> GetForUserAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken);

    Task<ProjectMembership?> GetForUpdateAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken);
    void Add(ProjectData project, UserId managerId);

    void Update(ProjectData project);

    void Remove(Guid projectId);
}
