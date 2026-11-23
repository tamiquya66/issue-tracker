using IssueTracker.Contracts.Projects;

namespace IssueTracker.Application.Projects;

public sealed record ProjectData(
    Guid Id,
    string Name,
    string Key,
    string? Description)
{
    internal ProjectResponse ToResponse(IReadOnlyList<string> roles) =>
        new(Id, Name, Key, Description, roles);
}
