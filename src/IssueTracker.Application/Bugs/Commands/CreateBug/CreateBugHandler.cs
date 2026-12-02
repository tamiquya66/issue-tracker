using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Commands.CreateBug;

public sealed class CreateBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock) : ICommandHandler<BugResponse, CreateBugCommand>
{
    public async Task<Result<BugResponse, Error>> Handle(CreateBugCommand command, CancellationToken cancellationToken)
    {
        var membership = await projects.GetMembershipAsync(command.ProjectId, command.UserId, cancellationToken);
        if (membership is null)
        {
            return ProjectErrors.NotFound();
        }

        if (!BugAccessPolicy.IsTester(membership))
        {
            return BugErrors.TesterRequired();
        }

        var report = BugReportData.FromRequest(command.Report);
        var softwareError = await BugAccessPolicy.ValidateSoftwareAsync(projects, command.ProjectId, report, cancellationToken);
        if (softwareError is not null)
        {
            return softwareError;
        }

        var bug = await bugs.CreateAsync(command.ProjectId, command.UserId, report,
            clock.UtcNow, cancellationToken);

        return bug is null
            ? ProjectErrors.NotFound()
            : bug.ToResponse(BugAccessPolicy.AvailableActions(bug, membership, command.UserId));
    }
}
