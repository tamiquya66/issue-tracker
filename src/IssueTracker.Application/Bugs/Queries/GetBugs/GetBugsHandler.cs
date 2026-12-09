using System.Globalization;
using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetBugs;

public sealed class GetBugsHandler(IBugRepository bugs, IBugProjectReader projects)
    : IQueryHandler<GetBugsResponse, GetBugsQuery>
{
    public async Task<Result<GetBugsResponse, Error>> Handle(GetBugsQuery query, CancellationToken cancellationToken)
    {
        if (await projects.GetMembershipAsync(query.ProjectId, query.UserId, cancellationToken) is null)
        {
            return ProjectErrors.NotFound();
        }

        IEnumerable<BugData> results = await bugs.ListByProjectAsync(query.ProjectId, cancellationToken);
        if (query.Status is { } status && BugStatusNames.TryParse(status, out var bugStatus))
        {
            results = results.Where(bug => bug.Status == bugStatus);
        }

        if (query.SoftwareId is { } softwareId)
        {
            results = results.Where(bug => bug.Report.SoftwareId == softwareId);
        }

        results = query.Filter?.Trim().ToLowerInvariant() switch
        {
            "mine" => results.Where(bug => bug.AssigneeId == query.UserId && !bug.Status.IsResolved()),
            "free" => results.Where(bug => bug.AssigneeId is null && !bug.Status.IsResolved()),
            "awaiting_verification" => results.Where(bug => bug.Status is BugStatus.Fixed),
            _ => results
        };
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            var isNumber = int.TryParse(search.TrimStart('#'), NumberStyles.None, CultureInfo.InvariantCulture, out var number);
            results = results.Where(bug =>
                (isNumber && bug.Number == number)
                || string.Equals(bug.Key, search, StringComparison.OrdinalIgnoreCase)
                || bug.Report.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var sorted = results.OrderByDescending(bug => bug.CreatedAt)
            .ThenByDescending(bug => bug.Number)
            .ToArray();
        var offset = ((long)query.Page - 1) * query.PageSize;
        BugSummaryResponse[] items = offset >= sorted.Length
            ? []
            : sorted.Skip((int)offset).Take(query.PageSize).Select(bug => bug.ToSummary()).ToArray();

        return new GetBugsResponse(items, sorted.Length, query.Page, query.PageSize);
    }
}
