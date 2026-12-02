namespace IssueTracker.Contracts.Softwares;

public record UpdateSoftwareRequest(
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment);