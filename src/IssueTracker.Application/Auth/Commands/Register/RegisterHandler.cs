
using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Auth;
using IssueTracker.Domain.ProjectMembers;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.Extensions.Logging;

namespace IssueTracker.Application.Auth.Commands.Register;

public sealed class RegisterHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IDateTimeProvider dateTimeProvider,
    ILogger<RegisterHandler> logger)
    : ICommandHandler<RegisterResponse, RegisterCommand>
{
    public async Task<Result<RegisterResponse, Error>> Handle(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var emailResult = Email.Create(command.Email);

        if (emailResult.IsFailure)
        {
            return emailResult.Error;
        }

        var exists = await userRepository.ExistsByEmailAsync(
            emailResult.Value,
            cancellationToken);

        if (exists)
        {
            return AuthErrors.EmailAlreadyExists();
        }

        var passwordHash = passwordHasher.Hash(command.Password);

        var userResult = User.Create(
            emailResult.Value,
            passwordHash,
            command.Name,
            UserRole.Developer,
            dateTimeProvider.UtcNow);

        if (userResult.IsFailure)
        {
            return userResult.Error;
        }

        var user = userResult.Value;

        userRepository.Add(user);

        var saveResult = await unitOfWork.SaveChangesAsync(
            cancellationToken);

        if (saveResult.IsFailure)
        {
            return saveResult.Error;
        }

        logger.LogInformation(
            "Зарегистрирован пользователь {UserId}",
            user.Id.Value);

        return new RegisterResponse(
            user.Id.Value,
            user.Email.Value,
            user.Name,
            user.Role.Value,
            user.IsActive,
            user.CreatedAt);
    }
}
