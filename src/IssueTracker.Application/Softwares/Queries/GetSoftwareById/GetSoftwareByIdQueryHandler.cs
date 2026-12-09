using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Softwares;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareById;

public class GetSoftwareByIdQueryHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<GetSoftwareByIdQuery, Result<SoftwareDetailsResponse, Error>>
{
    public async Task<Result<SoftwareDetailsResponse, Error>> Handle(GetSoftwareByIdQuery request, CancellationToken cancellationToken)
    {
        var software = await softwareRepository.GetByIdWithVersionsAsync(request.SoftwareId, cancellationToken);
        if (software is null)
        {
            return SoftwareErrors.NotFound();
        }

        var accessError = await SoftwareAccess.CheckAsync(projects, software.ProjectId, request.UserId, false, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        var versions = software.Versions
            .OrderByDescending(version => version.CreatedAt)
            .Select(version => new VersionResponse(version.Id, version.SoftwareId, version.VersionNumber,
                version.PlannedReleaseDate, version.ReleasedAt, version.IsReleased))
            .ToList();

        return new SoftwareDetailsResponse(software.Id, software.ProjectId, software.Name, software.Description,
            software.RepositoryUrl, software.Environment, software.CreatedAt, versions);
    }
}
