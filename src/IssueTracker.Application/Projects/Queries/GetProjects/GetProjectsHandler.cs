using CSharpFunctionalExtensions;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Projects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Queries.GetProjects;

public sealed class GetProjectsHandler(IProjectRepository projectRepository)
    : IQueryHandler<IReadOnlyList<ProjectResponse>, GetProjectsQuery>
{
    public async Task<Result<IReadOnlyList<ProjectResponse>, Error>> Handle(
        GetProjectsQuery query,
        CancellationToken cancellationToken)
    {
        var memberships = await projectRepository.ListForUserAsync(query.UserId, cancellationToken);
        var projects = memberships
            .Select(x => x.Project.ToResponse(x.Roles))
            .ToArray();

        return Result.Success<IReadOnlyList<ProjectResponse>, Error>(projects);
    }
}
