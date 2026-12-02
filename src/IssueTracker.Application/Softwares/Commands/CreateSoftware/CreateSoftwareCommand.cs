using IssueTracker.Domain.Users;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.CreateSoftware;

public record CreateSoftwareCommand(
    Guid ProjectId,
    UserId UserId,
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment,
    List<InitialVersionItem>? Versions) : IRequest<Guid>;

public record InitialVersionItem(string VersionNumber, DateTime? PlannedReleaseDate);