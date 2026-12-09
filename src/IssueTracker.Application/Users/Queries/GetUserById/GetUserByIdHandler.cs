using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Users;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdHandler(
    IUserRepository userRepository)
    : IQueryHandler<GetUserByIdResponse, GetUserByIdQuery>
{
    public async Task<Result<GetUserByIdResponse, Error>> Handle(
        GetUserByIdQuery query,
        CancellationToken cancellationToken)
    {
        var idResult = UserId.Create(query.Id);

        if (idResult.IsFailure)
        {
            return idResult.Error;
        }

        var userResult = await userRepository.GetByIdAsync(
            idResult.Value,
            cancellationToken);

        if (userResult.IsFailure)
        {
            return userResult.Error;
        }

        var user = userResult.Value;

        if (!user.IsActive)
        {
            return UserErrors.NotFound();
        }

        return new GetUserByIdResponse(
            user.Id.Value,
            user.Email.Value,
            user.Name,
            user.Role.Value,
            user.IsActive,
            user.CreatedAt);
    }
}