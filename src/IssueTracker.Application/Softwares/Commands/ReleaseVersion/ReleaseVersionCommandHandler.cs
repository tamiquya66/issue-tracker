using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Application.Software.Commands.ReleaseVersion;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.ReleaseVersion;

public class ReleaseVersionCommandHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects,
    IDateTimeProvider clock) : IRequestHandler<ReleaseVersionCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(ReleaseVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await softwareRepository.GetVersionByIdAsync(request.VersionId, cancellationToken);
        if (version is null)
        {
            return SoftwareErrors.VersionNotFound();
        }

        var software = await softwareRepository.GetByIdAsync(version.SoftwareId, cancellationToken);
        if (software is null)
        {
            return SoftwareErrors.NotFound();
        }

        var accessError = await SoftwareAccess.CheckAsync(projects, software.ProjectId, request.UserId, true, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        var released = await softwareRepository.TryReleaseVersionAsync(version.Id, clock.UtcNow.UtcDateTime, cancellationToken);
        return released ? UnitResult.Success<Error>() : SoftwareErrors.AlreadyReleased();
    }
}
