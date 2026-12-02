using MediatR;

namespace IssueTracker.Application.Software.Commands.ReleaseVersion;

public record ReleaseVersionCommand(
    Guid VersionId,
    Guid CurrentUserId) : IRequest;