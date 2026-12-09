using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Queries.GetProjects;

public sealed record GetProjectsQuery(UserId UserId) : IQuery;
