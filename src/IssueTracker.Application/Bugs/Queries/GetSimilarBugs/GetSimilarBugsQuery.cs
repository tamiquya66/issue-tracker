using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetSimilarBugs;

public sealed record GetSimilarBugsQuery(UserId UserId, Guid ProjectId, string? Title) : IQuery;
