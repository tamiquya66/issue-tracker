using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Application.Services;
using IssueTracker.Contracts.Auth;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;
using Microsoft.Extensions.Logging;

namespace IssueTracker.Application.Auth.Commands.Login;

public sealed class LoginHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    ILogger<LoginHandler> logger)
    : ICommandHandler<LoginResponse, LoginCommand>
{
    public async Task<Result<LoginResponse, Error>> Handle(
        LoginCommand command,
        CancellationToken cancellationToken)
    {
        var emailResult = Email.Create(command.Email);

        if (emailResult.IsFailure)
        {
            return AuthErrors.InvalidCredentials();
        }

        var userResult = await userRepository.GetByEmailAsync(
            emailResult.Value,
            cancellationToken);

        if (userResult.IsFailure)
        {
            return userResult.Error.Type == ErrorType.NOT_FOUND
                ? AuthErrors.InvalidCredentials()
                : userResult.Error;
        }

        var user = userResult.Value;

        if (!passwordHasher.Verify(
                command.Password,
                user.PasswordHash))
        {
            return AuthErrors.InvalidCredentials();
        }

        if (!user.IsActive)
        {
            return AuthErrors.InvalidCredentials();
        }

        var token = jwtTokenGenerator.Generate(user);

        logger.LogInformation(
            "Пользователь {UserId} успешно авторизован",
            user.Id.Value);

        return new LoginResponse(
            token,
            new UserResponse(
                user.Id.Value,
                user.Email.Value,
                user.Name,
                user.Role.Value));
    }
}