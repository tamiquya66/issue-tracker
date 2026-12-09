using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.AddVersion;

public record AddVersionCommand(
    Guid SoftwareId,
    UserId UserId,
    string VersionNumber,
    DateTime? PlannedReleaseDate) : IRequest<Result<Guid, Error>>;