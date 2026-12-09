using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Software.Commands.ReleaseVersion;

public record ReleaseVersionCommand(
    Guid VersionId,
    UserId UserId) : IRequest<UnitResult<Error>>;