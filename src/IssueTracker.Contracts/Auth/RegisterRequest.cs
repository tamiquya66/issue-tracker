namespace IssueTracker.Contracts.Auth;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string Name);
