namespace IssueTracker.Contracts.Users;

public sealed record GetUsersRequest(
    int Page = 1,
    int Limit = 20);