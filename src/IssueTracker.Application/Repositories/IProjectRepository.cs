using IssueTracker.Application.Projects;
using IssueTracker.Domain.Users;

namespace IssueTracker.Application.Repositories;

public sealed record ProjectMemberInfo(
    Guid UserId,
    string Name,
    string Email,
    IReadOnlyList<string> Roles,
    bool IsActive);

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
    
    Task<IReadOnlyList<ProjectMemberInfo>> ListMembersAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task UpsertMemberAsync(
        Guid projectId,
        UserId userId,
        IReadOnlyList<string> roles,
        CancellationToken cancellationToken);

    
    void Add(ProjectData project, UserId managerId);

    void Update(ProjectData project);

    void Remove(Guid projectId);
}

