using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.Extensions.Logging;

namespace IssueTracker.Application.Users.Commands.DeleteUser;

public sealed class DeleteUserHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeleteUserHandler> logger)
    : ICommandHandler<bool, DeleteUserCommand>
{
    public async Task<Result<bool, Error>> Handle(
        DeleteUserCommand command,
        CancellationToken cancellationToken)
    {
        var idResult = UserId.Create(command.Id);

        if (idResult.IsFailure)
        {
            return idResult.Error;
        }

        var requesterResult = UserId.Create(command.RequesterId);

        if (requesterResult.IsFailure)
        {
            return requesterResult.Error;
        }

        if (idResult.Value != requesterResult.Value)
        {
            return UserErrors.Forbidden();
        }

        var user = await userRepository.GetForUpdateAsync(
            idResult.Value,
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return UserErrors.NotFound();
        }

        user.Deactivate();
        
        var saveResult = await unitOfWork.SaveChangesAsync(
            cancellationToken);

        if (saveResult.IsFailure)
        {
            return saveResult.Error;
        }

        logger.LogInformation(
            "Пользователь деактивирован {UserId}",
            user.Id.Value);

        return Result.Success<bool, Error>(true);
    }
}