using IssueTracker.Application.Repositories;
using IssueTracker.Application.Software.Queries.GetSoftwareVersions;
using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareVersions;

public class GetSoftwareVersionsQueryHandler
    : IRequestHandler<GetSoftwareVersionsQuery, List<VersionResponse>>
{
    private readonly ISoftwareRepository _softwareRepository;

    public GetSoftwareVersionsQueryHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task<List<VersionResponse>> Handle(
        GetSoftwareVersionsQuery request,
        CancellationToken cancellationToken)
    {
        var versions = await _softwareRepository.GetVersionsBySoftwareIdAsync(request.SoftwareId, cancellationToken);

        return versions
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VersionResponse(
                v.Id,
                v.SoftwareId,
                v.VersionNumber,
                v.PlannedReleaseDate,
                v.ReleasedAt,
                v.IsReleased))
            .ToList();
    }
}