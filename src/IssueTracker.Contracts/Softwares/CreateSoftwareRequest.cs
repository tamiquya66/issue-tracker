namespace IssueTracker.Contracts.Softwares;

public record CreateSoftwareRequest(
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment,
    List<CreateInitialVersionDto>? Versions);

public record CreateInitialVersionDto(
    string VersionNumber,
    DateTime? PlannedReleaseDate);