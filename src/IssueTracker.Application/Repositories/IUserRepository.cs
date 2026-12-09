using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;

using IssueTracker.Shared.Pagination;
using CSharpFunctionalExtensions;
using IssueTracker.Domain.ValueObjects;
using IssueTracker.Shared.Pagination;

namespace IssueTracker.Application.Repositories;

public interface IUserRepository
{
    Task<Result<User, Error>> GetByIdAsync(
        UserId id,
        CancellationToken cancellationToken);

    Task<Result<User, Error>> GetByEmailAsync(
        Email email,
        CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(
        Email email,
        CancellationToken cancellationToken);

    void Add(User user);

    Task<User?> GetForUpdateAsync(
        UserId userId,
        CancellationToken cancellationToken);

    Task<PagedResult<User>> SearchByProjectAsync(
        UserSearchFilter filter,
        CancellationToken cancellationToken);
}