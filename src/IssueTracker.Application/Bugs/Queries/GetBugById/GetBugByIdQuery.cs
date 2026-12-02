using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetBugById;

public sealed record GetBugByIdQuery(UserId UserId, Guid BugId) : IQuery;
