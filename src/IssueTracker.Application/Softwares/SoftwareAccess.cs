using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;

namespace IssueTracker.Application.Softwares;

internal static class SoftwareAccess
{
    internal static async Task<Error?> CheckAsync(
        IProjectRepository projects, Guid projectId, UserId userId, bool requireManager,
        CancellationToken cancellationToken)
    {
        var membership = await projects.GetForUserAsync(projectId, userId, cancellationToken);
        if (membership is null)
        {
            return ProjectErrors.NotFound();
        }

        return requireManager && !membership.CanManage ? ProjectErrors.ManagerRequired() : null;
    }
}
