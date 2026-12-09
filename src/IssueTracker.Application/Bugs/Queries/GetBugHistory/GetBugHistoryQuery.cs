using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetBugHistory;

public sealed record GetBugHistoryQuery(
    UserId UserId,
    Guid BugId,
    string? Type) : IQuery;