using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery(
    Guid RequesterId,
    Guid ProjectId,
    int Page,
    int Limit) : IQuery;
