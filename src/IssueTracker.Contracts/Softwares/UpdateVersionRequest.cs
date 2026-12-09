namespace IssueTracker.Contracts.Softwares;

public record UpdateVersionRequest(
    string VersionNumber,
    DateTime? PlannedReleaseDate);