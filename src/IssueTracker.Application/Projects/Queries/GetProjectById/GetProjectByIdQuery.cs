using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Queries.GetProjectById;

public sealed record GetProjectByIdQuery(UserId UserId, Guid ProjectId) : IQuery;
