using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Contracts.Users;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using IssueTracker.Shared.Abstractions;

namespace IssueTracker.Application.Users.Queries.GetUsers;

public sealed class GetUsersHandler(
    IUserRepository userRepository,
    IProjectRepository projectRepository)
    : IQueryHandler<GetUsersResponse, GetUsersQuery>
{
    private const int MaxLimit = 100;

    public async Task<Result<GetUsersResponse, Error>> Handle(
        GetUsersQuery query,
        CancellationToken cancellationToken)
    {
        if (query.ProjectId == Guid.Empty)
        {
            return CommonErrors.Validation(
                "project.id.empty",
                "Идентификатор проекта не может быть пустым",
                "project_id");
        }

        if (query.Page < 1)
        {
            return CommonErrors.Validation(
                "pagination.page.invalid",
                "Номер страницы должен быть не меньше 1",
                "page");
        }

        if (query.Limit < 1 || query.Limit > MaxLimit)
        {
            return CommonErrors.Validation(
                "pagination.limit.invalid",
                $"Размер страницы должен быть от 1 до {MaxLimit}",
                "limit");
        }

        var requester = UserId.Create(query.RequesterId);
        if (requester.IsFailure)
        {
            return AuthErrors.InvalidToken();
        }

        if (await projectRepository.GetForUserAsync(query.ProjectId, requester.Value, cancellationToken) is null)
        {
            return ProjectErrors.NotFound();
        }

        var filter = new UserSearchFilter(
            query.ProjectId,
            query.Page,
            query.Limit);

        var users = await userRepository.SearchByProjectAsync(
            filter,
            cancellationToken);

        var items = users.Items
            .Select(user => new UserListItemResponse(
                user.Id.Value,
                user.Email.Value,
                user.Name,
                user.Role.Value,
                user.CreatedAt))
            .ToArray();

        return new GetUsersResponse(
            items,
            users.Total,
            users.Page,
            users.Limit);
    }
}
