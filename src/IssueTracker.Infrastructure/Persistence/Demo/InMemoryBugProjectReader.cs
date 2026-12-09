using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using Microsoft.Extensions.Logging;

namespace IssueTracker.Infrastructure.Persistence.Demo;

internal sealed class InMemoryBugProjectReader(
    ILogger<InMemoryBugProjectReader> logger) : IBugProjectReader
{
    public Task<ProjectMembership?> GetMembershipAsync(
        Guid projectId, UserId userId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var testLogVar = Task.FromResult<ProjectMembership?>(null);
        logger.LogWarning(
            "ОПААААААА!!! {testLogVar}",
            Task.FromResult<ProjectMembership?>(null));
        if (projectId != BugDemoData.ProjectId)
        {
            
            return Task.FromResult<ProjectMembership?>(null);
        }

        string? role = null;
        if (userId == BugDemoData.TesterId || userId == BugDemoData.SecondTesterId)
        {
            role = "TESTER";
        }
        else if (userId == BugDemoData.DeveloperId)
        {
            role = "DEVELOPER";
        }
        else if (userId == BugDemoData.ManagerId)
        {
            role = ProjectMembership.ManagerRole;
        }

        return Task.FromResult<ProjectMembership?>(
            role is null ? null : new ProjectMembership(BugDemoData.Project, [role]));
    }

    public Task<bool> ContainsSoftwareAsync(Guid projectId, Guid softwareId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(projectId == BugDemoData.ProjectId && softwareId == BugDemoData.SoftwareId);
    }

    public Task<bool> ContainsVersionAsync(Guid softwareId, Guid versionId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(softwareId == BugDemoData.SoftwareId
                               && (versionId == BugDemoData.VersionId || versionId == BugDemoData.FixedVersionId));
    }
}