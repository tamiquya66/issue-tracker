using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IQuery;