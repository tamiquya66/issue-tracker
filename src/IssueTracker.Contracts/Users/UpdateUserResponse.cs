namespace IssueTracker.Contracts.Users;

public sealed record UpdateUserResponse(
    Guid Id,
    string Email,
    string Name);