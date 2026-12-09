using IssueTracker.Application.Errors;
using IssueTracker.Application.Projects;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;

namespace IssueTracker.Application.Bugs;

internal static class BugAccessPolicy
{
    private const string TesterRole = "TESTER";
    private const string DeveloperRole = "DEVELOPER";

    internal static bool CanReport(ProjectMembership membership) =>
        membership.CanManage || IsTester(membership);

    private static bool IsTester(ProjectMembership membership) =>
        membership.Roles.Contains(TesterRole, StringComparer.OrdinalIgnoreCase);

    internal static async Task<Error?> ValidateSoftwareAsync(
        IBugProjectReader projects, Guid projectId, BugReportData report, CancellationToken cancellationToken)
    {
        if (!await projects.ContainsSoftwareAsync(projectId, report.SoftwareId, cancellationToken))
        {
            return BugErrors.SoftwareOutsideProject();
        }

        return await projects.ContainsVersionAsync(report.SoftwareId, report.VersionId, cancellationToken)
            ? null
            : BugErrors.VersionOutsideSoftware();
    }

    internal static IReadOnlyList<string> AvailableActions(BugData bug, ProjectMembership membership, UserId userId)
    {
        if (bug.Status.IsResolved())
        {
            return [];
        }

        var actions = new List<string>();
        var tester = IsTester(membership);
        var author = bug.AuthorId == userId;
        if (author && CanReport(membership))
        {
            actions.Add("edit");
            if (bug.Status is BugStatus.NeedsInfo)
            {
                actions.Add("answer_clarification");
            }
        }

        if (membership.CanManage)
        {
            if (bug.Status is BugStatus.New)
            {
                actions.Add("start_review");
            }

            if (bug.Status is BugStatus.New or BugStatus.UnderReview or BugStatus.Planned)
            {
                actions.AddRange(["plan", "reject", "request_clarification"]);
            }
        }

        if (membership.Roles.Contains(DeveloperRole, StringComparer.OrdinalIgnoreCase))
        {
            if (bug.Status is BugStatus.Planned && (bug.AssigneeId is null || bug.AssigneeId == userId))
            {
                actions.Add("take");
            }

            if (bug.Status is BugStatus.InProgress && bug.AssigneeId == userId)
            {
                actions.Add("mark_fixed");
            }
        }

        if (tester && bug.Status is BugStatus.Fixed)
        {
            actions.AddRange(["close", "return_for_rework"]);
        }

        return actions.AsReadOnly();
    }
}
