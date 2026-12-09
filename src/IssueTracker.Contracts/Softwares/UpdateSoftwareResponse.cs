namespace IssueTracker.Contracts.Softwares;

public record UpdateSoftwareResponse(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment,
    DateTime CreatedAt,
    List<VersionResponse> Versions);