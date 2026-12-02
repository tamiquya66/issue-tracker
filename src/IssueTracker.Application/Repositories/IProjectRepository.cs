using IssueTracker.Application.Projects;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public interface IProjectRepository
{
<<<<<<< Updated upstream
    // Return only projects where the user and their membership are active.
=======
>>>>>>> Stashed changes
    Task<IReadOnlyList<ProjectMembership>> ListForUserAsync(
        UserId userId,
        CancellationToken cancellationToken);

    Task<ProjectMembership?> GetForUserAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken);

<<<<<<< Updated upstream
    // Lock the project and active membership in the current unit-of-work transaction.
=======
>>>>>>> Stashed changes
    Task<ProjectMembership?> GetForUpdateAsync(
        Guid projectId,
        UserId userId,
        CancellationToken cancellationToken);

<<<<<<< Updated upstream
    // Stage the project and its creator's MANAGER membership in a single unit of work.
=======
>>>>>>> Stashed changes
    void Add(ProjectData project, UserId managerId);

    void Update(ProjectData project);

<<<<<<< Updated upstream
    // Stage physical deletion. Related records are handled by the persistence adapter.
=======
>>>>>>> Stashed changes
    void Remove(Guid projectId);
}
