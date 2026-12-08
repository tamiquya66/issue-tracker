using IssueTracker.Application.Repositories;
using IssueTracker.Application.Software.Queries.GetSoftwareVersions;
using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Softwares.Queries.GetSoftwareVersions;

public class GetSoftwareVersionByIdQueryHandler
    : IRequestHandler<GetSoftwareVersionByIdQuery, VersionResponse?>
{
    private readonly ISoftwareRepository _softwareRepository;

    public GetSoftwareVersionByIdQueryHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task<VersionResponse?> Handle(
        GetSoftwareVersionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var versions = await _softwareRepository.GetVersionsBySoftwareIdAsync(request.SoftwareId, cancellationToken);

        var version = versions.FirstOrDefault(v => v.Id == request.VersionId);

        if (version is null)
        {
            return null;
        }

        return new VersionResponse(version.Id,
            version.SoftwareId,
            version.VersionNumber,
            version.PlannedReleaseDate,
            version.ReleasedAt,
            version.IsReleased);
    }
}
