using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetSimilarBugs;

public sealed partial class GetSimilarBugsHandler(IBugRepository bugs, IBugProjectReader projects)
    : IQueryHandler<IReadOnlyList<BugSummaryResponse>, GetSimilarBugsQuery>
{
    private const int SuggestionsLimit = 5;

    public async Task<Result<IReadOnlyList<BugSummaryResponse>, Error>> Handle(
        GetSimilarBugsQuery query,
        CancellationToken cancellationToken)
    {
        var membership = await projects.GetMembershipAsync(query.ProjectId, query.UserId, cancellationToken);
        if (membership is null)
        {
            return ProjectErrors.NotFound();
        }

        if (!BugAccessPolicy.CanReport(membership))
        {
            return BugErrors.ReporterRequired();
        }

        if (string.IsNullOrWhiteSpace(query.Title))
        {
            return Result.Success<IReadOnlyList<BugSummaryResponse>, Error>([]);
        }

        var title = query.Title.Trim();
        var words = Words(title).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var projectBugs = await bugs.ListByProjectAsync(query.ProjectId, cancellationToken);
        var similar = projectBugs
            .Select(bug => new
            {
                Bug = bug,
                Exact = string.Equals(bug.Report.Title, title, StringComparison.OrdinalIgnoreCase),
                Phrase = bug.Report.Title.Contains(title, StringComparison.OrdinalIgnoreCase),
                CommonWords = Words(bug.Report.Title).Distinct(StringComparer.OrdinalIgnoreCase).Count(words.Contains)
            })
            .Where(item => item.Phrase || item.CommonWords > 0)
            .OrderByDescending(item => item.Exact)
            .ThenByDescending(item => item.Phrase)
            .ThenByDescending(item => item.CommonWords)
            .ThenByDescending(item => item.Bug.CreatedAt)
            .Take(SuggestionsLimit)
            .Select(item => item.Bug.ToSummary())
            .ToArray();

        return Result.Success<IReadOnlyList<BugSummaryResponse>, Error>(similar);
    }

    private static IEnumerable<string> Words(string title) =>
        WordPattern().Matches(title).Select(match => match.Value).Where(word => word.Length >= 3);

    [GeneratedRegex(@"[\p{L}\p{N}]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WordPattern();
}
