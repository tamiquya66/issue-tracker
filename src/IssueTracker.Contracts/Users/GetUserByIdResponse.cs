namespace IssueTracker.Contracts.Users;

public sealed record GetUserByIdResponse(
    Guid Id,
    string Email,
    string Name,
    string Role,
    bool IsActive,
    DateTimeOffset CreatedAt);