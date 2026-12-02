using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Softwares;
using MediatR;

namespace IssueTracker.Application.Software.Queries.GetProjectSoftware;

public class GetProjectSoftwareQueryHandler
    : IRequestHandler<GetProjectSoftwareQuery, List<SoftwareListItemResponse>>
{
    private readonly ISoftwareRepository _softwareRepository;

    public GetProjectSoftwareQueryHandler(ISoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public async Task<List<SoftwareListItemResponse>> Handle(
        GetProjectSoftwareQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _softwareRepository.GetListByProjectIdAsync(request.ProjectId, cancellationToken);

        return items.Select(x => new SoftwareListItemResponse(
            x.Id,
            x.Name,
            x.RepositoryUrl,
            x.VersionsCount,
            x.OpenBugsCount)).ToList();
    }
}