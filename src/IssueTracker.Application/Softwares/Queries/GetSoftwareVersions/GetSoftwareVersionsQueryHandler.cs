using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Softwares;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareVersions;

public class GetSoftwareVersionsQueryHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<GetSoftwareVersionsQuery, Result<List<VersionResponse>, Error>>
{
    public async Task<Result<List<VersionResponse>, Error>> Handle(GetSoftwareVersionsQuery request, CancellationToken cancellationToken)
    {
        var software = await softwareRepository.GetByIdAsync(request.SoftwareId, cancellationToken);
        if (software is null)
        {
            return SoftwareErrors.NotFound();
        }

        var accessError = await SoftwareAccess.CheckAsync(projects, software.ProjectId, request.UserId, false, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        var versions = await softwareRepository.GetVersionsBySoftwareIdAsync(software.Id, cancellationToken);
        return versions
            .OrderByDescending(version => version.CreatedAt)
            .Select(version => new VersionResponse(version.Id, version.SoftwareId, version.VersionNumber,
                version.PlannedReleaseDate, version.ReleasedAt, version.IsReleased))
            .ToList();
    }
}
