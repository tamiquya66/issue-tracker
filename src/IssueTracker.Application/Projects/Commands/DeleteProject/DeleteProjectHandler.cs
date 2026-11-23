using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Commands.DeleteProject;

public sealed class DeleteProjectHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<Guid, DeleteProjectCommand>
{
    public async Task<Result<Guid, Error>> Handle(
        DeleteProjectCommand command,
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

        projectRepository.Remove(membership.Project.Id);
        var saved = await unitOfWork.SaveChangesAsync(cancellationToken);

        if (saved.IsFailure)
        {
            return saved.Error;
        }

        await transaction.CommitAsync(cancellationToken);

        return membership.Project.Id;
    }
}
