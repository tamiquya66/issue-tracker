using CSharpFunctionalExtensions;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Bugs;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetBugHistory;

public sealed class GetBugHistoryHandler(
    IBugRepository bugs,
    IBugProjectReader projects)
    : IQueryHandler<IReadOnlyList<BugHistoryEntryResponse>, GetBugHistoryQuery>
{
    public async Task<Result<IReadOnlyList<BugHistoryEntryResponse>, Error>> Handle(
        GetBugHistoryQuery query,
        CancellationToken cancellationToken)
    {
        var access = await BugAccess.LoadAsync(
            bugs,
            projects,
            query.BugId,
            query.UserId,
            cancellationToken);

        if (access.IsFailure)
        {
            return access.Error;
        }

        var type = query.Type?.Trim();

        IEnumerable<BugHistoryEntry> entries = access.Value.Bug.History;

        if (!string.IsNullOrEmpty(type))
        {
            entries = entries.Where(entry =>
                string.Equals(entry.Action, type, StringComparison.OrdinalIgnoreCase));
        }

        IReadOnlyList<BugHistoryEntryResponse> response = entries
            .OrderBy(entry => entry.OccurredAt)
            .Select(entry => new BugHistoryEntryResponse(
                entry.Action,
                entry.ActorId.Value,
                entry.OccurredAt,
                entry.Changes
                    .Select(change => new BugFieldChangeResponse(
                        change.Field,
                        change.Before,
                        change.After))
                    .ToArray()))
            .ToArray();

        return Result.Success<IReadOnlyList<BugHistoryEntryResponse>, Error>(response);
    }
}