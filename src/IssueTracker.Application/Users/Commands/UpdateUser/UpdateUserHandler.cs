using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Users;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.Extensions.Logging;

namespace IssueTracker.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateUserHandler> logger)
    : ICommandHandler<UpdateUserResponse, UpdateUserCommand>
{
    public async Task<Result<UpdateUserResponse, Error>> Handle(
        UpdateUserCommand command,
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

        var emailResult = Email.Create(command.Email);

        if (emailResult.IsFailure)
        {
            return emailResult.Error;
        }

        var user = await userRepository.GetForUpdateAsync(
            idResult.Value,
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return UserErrors.NotFound();
        }

        if (user.Email != emailResult.Value)
        {
            var exists = await userRepository.ExistsByEmailAsync(
                emailResult.Value,
                cancellationToken);

            if (exists)
            {
                return AuthErrors.EmailAlreadyExists();
            }
        }

        var updateResult = user.UpdateDetails(
            emailResult.Value,
            command.Name);

        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        var saveResult = await unitOfWork.SaveChangesAsync(
            cancellationToken);

        if (saveResult.IsFailure)
        {
            return saveResult.Error;
        }

        logger.LogInformation(
            "Данные пользователя изменены {UserId}",
            user.Id.Value);

        return new UpdateUserResponse(
            user.Id.Value,
            user.Email.Value,
            user.Name);
    }
}