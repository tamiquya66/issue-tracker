namespace IssueTracker.Application.Repositories;

public sealed record UserSearchFilter(
    //Guid ProjectId,
    int Page,
    int Limit);