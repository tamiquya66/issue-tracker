using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Comments.Queries.GetComments;

public sealed record GetCommentsQuery(
    UserId UserId,
    Guid BugId) : IQuery;