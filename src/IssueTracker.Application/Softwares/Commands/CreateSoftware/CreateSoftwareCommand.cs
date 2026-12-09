using IssueTracker.Domain.Users;
using CSharpFunctionalExtensions;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.CreateSoftware;

public record CreateSoftwareCommand(
    Guid ProjectId,
    UserId UserId,
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment,
    List<InitialVersionItem>? Versions) : IRequest<Result<Guid, Error>>;

public record InitialVersionItem(string VersionNumber, DateTime? PlannedReleaseDate);