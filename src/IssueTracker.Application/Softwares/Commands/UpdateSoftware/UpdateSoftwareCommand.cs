using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateSoftware;

public record UpdateSoftwareCommand(
    Guid SoftwareId,
    Guid CurrentUserId,
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment) : IRequest;