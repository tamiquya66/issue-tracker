namespace IssueTracker.Contracts.Projects;

public sealed record UpdateProjectRequest(
    string Name,
    string Key,
    string? Description);
