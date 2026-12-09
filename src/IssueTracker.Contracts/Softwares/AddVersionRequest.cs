namespace IssueTracker.Contracts.Softwares;

public record AddVersionRequest(
    string VersionNumber,
    DateTime? PlannedReleaseDate);