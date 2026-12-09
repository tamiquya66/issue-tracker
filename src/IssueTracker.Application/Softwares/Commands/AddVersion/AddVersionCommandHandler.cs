using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.AddVersion;

public class AddVersionCommandHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<AddVersionCommand, Result<Guid, Error>>
{
    public async Task<Result<Guid, Error>> Handle(AddVersionCommand request, CancellationToken cancellationToken)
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

        var version = software.AddVersion(request.VersionNumber, request.PlannedReleaseDate);
        await softwareRepository.AddVersionAsync(version, cancellationToken);
        return version.Id;
    }
}
