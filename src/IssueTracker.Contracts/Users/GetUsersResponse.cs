namespace IssueTracker.Contracts.Users;

public sealed record UserListItemResponse(
    Guid Id,
    string Email,
    string Name,
    string Role,
    DateTimeOffset CreatedAt);

public sealed record GetUsersResponse(
    IReadOnlyList<UserListItemResponse> Items,
    int Total,
    int Page,
    int Limit);