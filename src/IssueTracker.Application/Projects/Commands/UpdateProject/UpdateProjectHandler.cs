using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Projects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Commands.UpdateProject;

public sealed class UpdateProjectHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<ProjectResponse, UpdateProjectCommand>
{
    public async Task<Result<ProjectResponse, Error>> Handle(
        UpdateProjectCommand command,
        CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var membership = await projectRepository.GetForUpdateAsync(
            command.ProjectId,
            command.UserId,
            cancellationToken);

        if (membership is null)
        {
            return ProjectErrors.NotFound();
        }

        if (!membership.CanManage)
        {
            return ProjectErrors.ManagerRequired();
        }

        var project = membership.Project with
        {
            Name = command.Name.Trim(),
            Key = command.Key.Trim(),
            Description = command.Description?.Trim()
        };

        projectRepository.Update(project);
        var saved = await unitOfWork.SaveChangesAsync(cancellationToken);

        if (saved.IsFailure)
        {
            return saved.Error;
        }

        await transaction.CommitAsync(cancellationToken);

        return project.ToResponse(membership.Roles);
    }
}
