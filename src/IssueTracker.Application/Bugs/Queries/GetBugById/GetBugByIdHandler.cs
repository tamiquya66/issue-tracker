using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetBugById;

public sealed class GetBugByIdHandler(IBugRepository bugs, IBugProjectReader projects)
    : IQueryHandler<BugResponse, GetBugByIdQuery>
{
    public async Task<Result<BugResponse, Error>> Handle(GetBugByIdQuery query, CancellationToken cancellationToken)
    {
        var bug = await bugs.GetByIdAsync(query.BugId, cancellationToken);
        if (bug is null)
        {
            return BugErrors.NotFound();
        }

        var membership = await projects.GetMembershipAsync(bug.ProjectId, query.UserId, cancellationToken);
        return membership is null
            ? BugErrors.NotFound()
            : bug.ToResponse(BugAccessPolicy.AvailableActions(bug, membership, query.UserId));
    }
}
