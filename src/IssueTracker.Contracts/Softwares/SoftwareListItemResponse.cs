namespace IssueTracker.Contracts.Softwares;

public record SoftwareListItemResponse(
    Guid Id,
    string Name,
    string? RepositoryUrl,
    int VersionsCount,
    int OpenBugsCount);