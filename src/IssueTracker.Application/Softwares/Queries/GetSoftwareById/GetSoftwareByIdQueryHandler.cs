using IssueTracker.Application.Repositories;
using IssueTracker.Application.Softwares.Queries.GetSoftwareById;
using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareById;

public class GetSoftwareByIdQueryHandler
    : IRequestHandler<GetSoftwareByIdQuery, SoftwareDetailsResponse>
{
    private readonly ISoftwareRepository _softwareRepository;

    public GetSoftwareByIdQueryHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task<SoftwareDetailsResponse> Handle(
        GetSoftwareByIdQuery request,
        CancellationToken cancellationToken)
    {
        var software = await _softwareRepository.GetByIdWithVersionsAsync(request.SoftwareId, cancellationToken)
                       ?? throw new KeyNotFoundException("ПО не найдено.");

        var versions = software.Versions
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VersionResponse(
                v.Id,
                v.SoftwareId,
                v.VersionNumber,
                v.PlannedReleaseDate,
                v.ReleasedAt,
                v.IsReleased))
            .ToList();

        return new SoftwareDetailsResponse(
            software.Id,
            software.ProjectId,
            software.Name,
            software.Description,
            software.RepositoryUrl,
            software.Environment,
            software.CreatedAt,
            versions);
    }
}