using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

internal sealed class BugProjectReader(AppDbContext dbContext, IProjectRepository projects) : IBugProjectReader
{
    public Task<ProjectMembership?> GetMembershipAsync(Guid projectId, UserId userId, CancellationToken cancellationToken) =>
        projects.GetForUserAsync(projectId, userId, cancellationToken);

    public Task<bool> ContainsSoftwareAsync(Guid projectId, Guid softwareId, CancellationToken cancellationToken) =>
        dbContext.Software.AnyAsync(software => software.ProjectId == projectId && software.Id == softwareId, cancellationToken);

    public Task<bool> ContainsVersionAsync(Guid softwareId, Guid versionId, CancellationToken cancellationToken) =>
        dbContext.SoftwareVersions.AnyAsync(version => version.SoftwareId == softwareId && version.Id == versionId, cancellationToken);
}
