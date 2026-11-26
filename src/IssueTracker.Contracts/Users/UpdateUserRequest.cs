namespace IssueTracker.Contracts.Users;

public sealed record UpdateUserRequest(
    string Email,
    string Name);