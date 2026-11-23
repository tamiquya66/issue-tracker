using IssueTracker.Application.Projects;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public interface IProjectRepository
{
    // Return only projects where the user and their membership are active.
    Task<IReadOnlyList<ProjectMembership>> ListForUserAsync(
        UserId userId,
        CancellationToken cancellationToken);

    Task<ProjectMembership?> GetForUserAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken);

    // Lock the project and active membership in the current unit-of-work transaction.
    Task<ProjectMembership?> GetForUpdateAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken);

    // Stage the project and its creator's MANAGER membership in a single unit of work.
    void Add(ProjectData project, UserId managerId);

    void Update(ProjectData project);

    // Stage physical deletion. Related records are handled by the persistence adapter.
    void Remove(Guid projectId);
}
