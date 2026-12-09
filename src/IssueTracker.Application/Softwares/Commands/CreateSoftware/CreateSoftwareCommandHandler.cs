using CSharpFunctionalExtensions;
using IssueTracker.Application.Repositories;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Commands.CreateSoftware;

public class CreateSoftwareCommandHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<CreateSoftwareCommand, Result<Guid, Error>>
{
    public async Task<Result<Guid, Error>> Handle(CreateSoftwareCommand request, CancellationToken cancellationToken)
    {
        var accessError = await SoftwareAccess.CheckAsync(projects, request.ProjectId, request.UserId, true, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        var software = new Domain.Softwares.Software(
            request.ProjectId, request.Name, request.Description, request.RepositoryUrl, request.Environment);

        foreach (var version in request.Versions ?? [])
        {
            software.AddVersion(version.VersionNumber, version.PlannedReleaseDate);
        }

        await softwareRepository.AddAsync(software, cancellationToken);
        return software.Id;
    }
}
