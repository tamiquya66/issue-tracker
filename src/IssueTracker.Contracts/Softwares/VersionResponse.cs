namespace IssueTracker.Contracts.Softwares;

public record VersionResponse(
    Guid Id,
    Guid SoftwareId,
    string VersionNumber,
    DateTime? PlannedReleaseDate,
    DateTime? ReleasedAt,
    bool IsReleased);