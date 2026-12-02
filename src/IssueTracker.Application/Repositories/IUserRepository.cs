using CSharpFunctionalExtensions;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
<<<<<<< Updated upstream
<<<<<<< Updated upstream
using IssueTracker.Shared.Pagination;
=======
using CSharpFunctionalExtensions;
using IssueTracker.Domain.ValueObjects;
>>>>>>> Stashed changes
=======
using IssueTracker.Shared.Pagination;
>>>>>>> Stashed changes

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