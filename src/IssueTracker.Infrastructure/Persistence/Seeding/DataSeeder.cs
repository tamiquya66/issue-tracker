using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IssueTracker.Application.Services;
using IssueTracker.Domain.ProjectMembers;
using IssueTracker.Domain.Users;
using IssueTracker.Domain.ValueObjects;

namespace IssueTracker.Infrastructure.Persistence.Seeding;

public sealed class DataSeeder(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IDateTimeProvider dateTimeProvider,
    ILogger<DataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedUserAsync(cancellationToken);
    }

    // ЭТО ПРИМЕР ЗАПОЛНЕНИЯ
    private async Task SeedUserAsync(
        CancellationToken cancellationToken)
    {
        const string email = "librarian@test.local";
        const string password = "Librarian123!";
        const string name = "Тестовый библиотекарь";

        var emailResult = Email.Create(email);

        if (emailResult.IsFailure)
        {
            throw new InvalidOperationException(
                emailResult.Error.Message);
        }

        var existingUser = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Email == emailResult.Value,
                cancellationToken);

        if (existingUser is not null)
        {
            /*
            if (existingUser.Role != ProjectMemberRole.Librarian)
            {
                throw new InvalidOperationException(
                    $"Пользователь {email} уже существует, " +
                    "но не имеет роли LIBRARIAN");
            }
            */

            if (!existingUser.IsActive)
            {
                throw new InvalidOperationException(
                    $"Библиотекарь {email} существует, " +
                    "но его учётная запись неактивна");
            }

            logger.LogInformation(
                "Библиотекарь {Email} уже существует",
                email);

            return;
        }

        var passwordHash = passwordHasher.Hash(password);

        var userResult = User.Create(
            emailResult.Value,
            passwordHash,
            name,
            UserRole.TeamLead,
            dateTimeProvider.UtcNow);

        if (userResult.IsFailure)
        {
            throw new InvalidOperationException(
                userResult.Error.Message);
        }

        dbContext.Users.Add(userResult.Value);

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Создан руководитель проекта {Email}",
            email);
    }
}