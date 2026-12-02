using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateVersion;

public record UpdateVersionCommand(
    Guid VersionId,
    Guid CurrentUserId,
    string VersionNumber,
    DateTime? PlannedReleaseDate) : IRequest;