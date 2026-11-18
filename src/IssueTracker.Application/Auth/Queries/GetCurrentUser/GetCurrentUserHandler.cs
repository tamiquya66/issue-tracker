using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Auth;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Auth.Queries.GetCurrentUser;

public sealed class GetCurrentUserHandler(
    IUserRepository userRepository)
    : IQueryHandler<UserResponse, GetCurrentUserQuery>
{
    public async Task<Result<UserResponse, Error>> Handle(
        GetCurrentUserQuery query,
        CancellationToken cancellationToken)
    {
        var result = await userRepository.GetByIdAsync(
            query.UserId,
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.Type == ErrorType.NOT_FOUND
                ? AuthErrors.InvalidToken()
                : result.Error;
        }

        var user = result.Value;

        if (!user.IsActive)
        {
            return AuthErrors.InvalidToken();
        }

        return new UserResponse(
            user.Id.Value,
            user.Email.Value,
            user.Name,
            user.Role.Value);
    }
}