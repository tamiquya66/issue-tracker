using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Commands.UpdateBug;

public sealed class UpdateBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock) : ICommandHandler<BugResponse, UpdateBugCommand>
{
    public async Task<Result<BugResponse, Error>> Handle(UpdateBugCommand command, CancellationToken cancellationToken)
    {
        var bug = await bugs.GetByIdAsync(command.BugId, cancellationToken);
        if (bug is null)
        {
            return BugErrors.NotFound();
        }

        var membership = await projects.GetMembershipAsync(bug.ProjectId, command.UserId, cancellationToken);
        if (membership is null)
        {
            return BugErrors.NotFound();
        }

        if (!BugAccessPolicy.CanReport(membership))
        {
            return BugErrors.ReporterRequired();
        }

        if (bug.AuthorId != command.UserId)
        {
            return BugErrors.AuthorRequired();
        }

        if (bug.Status.IsResolved())
        {
            return BugErrors.NotEditable();
        }

        var report = BugReportData.FromRequest(command.Report);
        var softwareError = await BugAccessPolicy.ValidateSoftwareAsync(projects, bug.ProjectId, report, cancellationToken);
        if (softwareError is not null)
        {
            return softwareError;
        }

        var changes = bug.Report.ChangesTo(report);
        if (changes.Count == 0)
        {
            return bug.ToResponse(BugAccessPolicy.AvailableActions(bug, membership, command.UserId));
        }

        var now = clock.UtcNow;
        var entry = new BugHistoryEntry("REPORT_EDITED", command.UserId, now, changes);
        var updated = bug with
        {
            Report = report,
            UpdatedAt = now,
            History = Array.AsReadOnly<BugHistoryEntry>([.. bug.History, entry]),
            Revision = bug.Revision + 1
        };
        if (!await bugs.TryUpdateAsync(updated, bug.Revision, cancellationToken))
        {
            return BugErrors.ConcurrentUpdate();
        }

        return updated.ToResponse(BugAccessPolicy.AvailableActions(updated, membership, command.UserId));
    }
}
