namespace IssueTracker.Contracts.Projects;

public sealed record ProjectResponse(
    Guid Id,
    string Name,
    string Key,
    string? Description,
    IReadOnlyList<string> Roles);
