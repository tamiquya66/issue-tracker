using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;

namespace IssueTracker.Application.Bugs;

internal sealed record BugContext(BugData Bug, ProjectMembership Membership);

internal static class BugAccess
{
    internal static async Task<Result<BugContext, Error>> LoadAsync(
        IBugRepository bugs,
        IBugProjectReader projects,
        Guid bugId,
        UserId userId,
        CancellationToken cancellationToken)
    {
        var bug = await bugs.GetByIdAsync(bugId, cancellationToken);

        if (bug is null)
        {
            return BugErrors.NotFound();
        }

        var membership = await projects.GetMembershipAsync(
            bug.ProjectId,
            userId,
            cancellationToken);

        if (membership is null)
        {
            return BugErrors.NotFound();
        }

        return new BugContext(bug, membership);
    }
}