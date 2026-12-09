using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Projects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Queries.GetProjectById;

public sealed class GetProjectByIdHandler(IProjectRepository projectRepository)
    : IQueryHandler<ProjectResponse, GetProjectByIdQuery>
{
    public async Task<Result<ProjectResponse, Error>> Handle(
        GetProjectByIdQuery query,
        CancellationToken cancellationToken)
    {
        var membership = await projectRepository.GetForUserAsync(
            query.ProjectId,
            query.UserId,
            cancellationToken);

        return membership is null
            ? ProjectErrors.NotFound()
            : membership.Project.ToResponse(membership.Roles);
    }
}
