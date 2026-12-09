using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Projects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Projects.Commands.CreateProject;

public sealed class CreateProjectHandler(
    IUserRepository userRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<ProjectResponse, CreateProjectCommand>
{
    public async Task<Result<ProjectResponse, Error>> Handle(
        CreateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var userResult = await userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (userResult.IsFailure)
        {
            return userResult.Error.Type == ErrorType.NOT_FOUND
                ? AuthErrors.InvalidToken()
                : userResult.Error;
        }

        if (!userResult.Value.IsActive)
        {
            return AuthErrors.InvalidToken();
        }

        var project = new ProjectData(
            Guid.NewGuid(),
            command.Name.Trim(),
            command.Key.Trim(),
            command.Description?.Trim());

        projectRepository.Add(project, command.UserId);
        var saved = await unitOfWork.SaveChangesAsync(cancellationToken);

        return saved.IsFailure
            ? saved.Error
            : project.ToResponse([ProjectMembership.ManagerRole]);
    }
}
