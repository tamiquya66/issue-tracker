using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.Extensions.Logging;

namespace IssueTracker.Application.Bugs.Commands.CreateBug;

public sealed class CreateBugHandler(
    IBugRepository bugs,
    IBugProjectReader projects,
    IDateTimeProvider clock,
    ILogger<CreateBugHandler> logger) : ICommandHandler<BugResponse, CreateBugCommand>
{
    public async Task<Result<BugResponse, Error>> Handle(CreateBugCommand command, CancellationToken cancellationToken)
    {
        var membership = await projects.GetMembershipAsync(command.ProjectId, command.UserId, cancellationToken);
        if (membership is null)
        {
            logger.LogWarning(
                "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!Не удалось создать баг: проект {ProjectId} не найден или пользователь {UserId} не является его участником",
                command.ProjectId,
                command.UserId);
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

        var bug = await bugs.CreateAsync(command.ProjectId, membership.Project.Key, command.UserId, report,
            clock.UtcNow, cancellationToken);

        return bug.ToResponse(BugAccessPolicy.AvailableActions(bug, membership, command.UserId));
    }
}
