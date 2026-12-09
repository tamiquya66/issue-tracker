using IssueTracker.Domain.Users;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Bugs.Queries.GetBugs;

public sealed record GetBugsQuery(
    UserId UserId,
    Guid ProjectId,
    string? Status,
    string? Search,
    string? Filter,
    Guid? SoftwareId,
    int Page,
    int PageSize) : IQueryValidation;
