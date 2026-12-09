using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateSoftware;

public record UpdateSoftwareCommand(
    Guid SoftwareId,
    UserId UserId,
    string Name,
    string? Description,
    string? RepositoryUrl,
    string? Environment) : IRequest<UnitResult<Error>>;