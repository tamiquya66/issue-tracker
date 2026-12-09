using CSharpFunctionalExtensions;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Softwares;
using IssueTracker.Contracts.Softwares;
using IssueTracker.Shared;
using MediatR;

namespace IssueTracker.Application.Software.Queries.GetProjectSoftware;

public class GetProjectSoftwareQueryHandler(
    ISoftwareRepository softwareRepository,
    IProjectRepository projects) : IRequestHandler<GetProjectSoftwareQuery, Result<List<SoftwareListItemResponse>, Error>>
{
    public async Task<Result<List<SoftwareListItemResponse>, Error>> Handle(GetProjectSoftwareQuery request, CancellationToken cancellationToken)
    {
        var accessError = await SoftwareAccess.CheckAsync(projects, request.ProjectId, request.UserId, false, cancellationToken);
        if (accessError is not null)
        {
            return accessError;
        }

        var items = await softwareRepository.GetListByProjectIdAsync(request.ProjectId, cancellationToken);
        return items.Select(item => new SoftwareListItemResponse(
            item.Id, item.Name, item.RepositoryUrl, item.VersionsCount, item.OpenBugsCount)).ToList();
    }
}
