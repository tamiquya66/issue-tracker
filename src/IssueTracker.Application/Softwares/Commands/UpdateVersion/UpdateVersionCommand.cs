using CSharpFunctionalExtensions;
using IssueTracker.Contracts.Softwares;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateVersion;

public record UpdateVersionCommand(
    Guid SoftwareId,
    Guid VersionId,
    UserId UserId,
    string VersionNumber,
    DateTime? PlannedReleaseDate) : IRequest<Result<VersionResponse, Error>>;