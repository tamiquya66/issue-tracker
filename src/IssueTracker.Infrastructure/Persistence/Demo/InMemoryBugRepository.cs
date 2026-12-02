using System.Globalization;
using IssueTracker.Application.Bugs;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Domain.Users;

namespace IssueTracker.Infrastructure.Persistence.Demo;

internal sealed class InMemoryBugRepository : IBugRepository
{
    private readonly Lock _gate = new();
    private readonly Dictionary<Guid, BugData> _bugs;
    private readonly Dictionary<Guid, int> _lastNumbers;

    public InMemoryBugRepository(IDateTimeProvider clock)
    {
        var seeds = BugDemoData.Seed(clock.UtcNow);
        _bugs = seeds.ToDictionary(bug => bug.Id);
        _lastNumbers = seeds.GroupBy(bug => bug.ProjectId)
            .ToDictionary(group => group.Key, group => group.Max(bug => bug.Number));
    }

    public Task<IReadOnlyList<BugData>> ListByProjectAsync(Guid projectId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<BugData>>(
                _bugs.Values.Where(bug => bug.ProjectId == projectId).ToArray());
        }
    }

    public Task<BugData?> GetByIdAsync(Guid bugId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            return Task.FromResult(_bugs.GetValueOrDefault(bugId));
        }
    }

    public Task<BugData> CreateAsync(
        Guid projectId, string projectKey, UserId authorId, BugReportData report,
        DateTimeOffset createdAt, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            var number = _lastNumbers.GetValueOrDefault(projectId) + 1;
            var key = string.Create(CultureInfo.InvariantCulture, $"{projectKey}-{number}");
            var bug = new BugData(Guid.NewGuid(), projectId, number, key, authorId, createdAt, report);
            _bugs.Add(bug.Id, bug);
            _lastNumbers[projectId] = number;
            return Task.FromResult(bug);
        }
    }

    public Task<bool> TryUpdateAsync(BugData bug, long expectedRevision, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (!_bugs.TryGetValue(bug.Id, out var current) || current.Revision != expectedRevision)
            {
                return Task.FromResult(false);
            }

            _bugs[bug.Id] = bug;
            return Task.FromResult(true);
        }
    }
}
