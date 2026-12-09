using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Softwares;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.UpdateVersion;

public class UpdateVersionCommandHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<UpdateVersionCommand, Result<VersionResponse, Error>>
{
    public async Task<Result<VersionResponse, Error>> Handle(UpdateVersionCommand request, CancellationToken cancellationToken)
    {
        var software = await softwareRepository.GetByIdAsync(request.SoftwareId, cancellationToken);
        if (software is null)
        {
            return SoftwareErrors.NotFound();
        }

        var accessError = await SoftwareAccess.CheckAsync(projects, software.ProjectId, request.UserId, true, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        var version = await softwareRepository.GetVersionByIdAsync(request.VersionId, cancellationToken);
        if (version is null || version.SoftwareId != software.Id)
        {
            return SoftwareErrors.VersionNotFound();
        }

        version.Update(request.VersionNumber, request.PlannedReleaseDate);
        await softwareRepository.UpdateVersionAsync(version, cancellationToken);
        return new VersionResponse(version.Id, version.SoftwareId, version.VersionNumber,
            version.PlannedReleaseDate, version.ReleasedAt, version.IsReleased);
    }
}
