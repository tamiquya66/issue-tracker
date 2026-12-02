using MediatR;

namespace IssueTracker.Application.Softwares.Commands.AddVersion;

public record AddVersionCommand(
    Guid SoftwareId,
    Guid CurrentUserId,
    string VersionNumber,
    DateTime? PlannedReleaseDate) : IRequest<Guid>;