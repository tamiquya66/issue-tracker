using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Auth.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(UserId UserId) : IQuery;