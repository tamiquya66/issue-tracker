namespace IssueTracker.Contracts.Auth;

public sealed record RegisterResponse(
    Guid Id,
    string Email,
    string Name,
    string Role,
    bool IsActive,
    DateTimeOffset CreatedAt);