using IssueTracker.Shared.Pagination;
using CSharpFunctionalExtensions;
using IssueTracker.Application.Repositories;
using IssueTracker.Domain.Users;
using IssueTracker.Shared;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(
    AppDbContext dbContext) : IUserRepository
{
    public async Task<Result<User, Error>> GetByIdAsync(
        UserId id,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (user is null)
        {
            return CommonErrors.NotFound(
                "user.not.found",
                "Пользователь не найден");
        }

        return user;
    }

    public async Task<Result<User, Error>> GetByEmailAsync(
        Email email,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Email == email,
                cancellationToken);

        if (user is null)
        {
            return CommonErrors.NotFound(
                "user.not.found",
                "Пользователь не найден");
        }

        return user;
    }

    public Task<bool> ExistsByEmailAsync(
        Email email,
        CancellationToken cancellationToken)
    {
        return dbContext.Users.AnyAsync(
            x => x.Email == email,
            cancellationToken);
    }

    public void Add(User user)
    {
        dbContext.Users.Add(user);
    }

    public async Task<User?> GetForUpdateAsync(
        UserId userId,
        CancellationToken cancellationToken)
    {
        var users = await dbContext.Users
            .FromSqlInterpolated(
                $"SELECT * FROM users WHERE id = {userId.Value} FOR UPDATE")
            .ToListAsync(cancellationToken);

        return users.SingleOrDefault();
    }

    public async Task<PagedResult<User>> SearchByProjectAsync(
        UserSearchFilter filter,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Users
            .AsNoTracking()
            .Where(user => user.IsActive && dbContext.ProjectMembers.Any(member =>
                member.ProjectId == filter.ProjectId && member.UserId == user.Id && member.IsActive));

        var total = await query.CountAsync(cancellationToken);

        var offset = ((long)filter.Page - 1) * filter.Limit;
        var items = offset >= total
            ? []
            : await query.OrderBy(user => user.Name)
                .ThenBy(user => user.CreatedAt)
                .ThenBy(user => user.Id)
                .Skip((int)offset)
                .Take(filter.Limit)
                .ToListAsync(cancellationToken);

        return new PagedResult<User>(
            items,
            total,
            filter.Page,
            filter.Limit);
    }
}
