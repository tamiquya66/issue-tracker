using CSharpFunctionalExtensions;
using IssueTracker.Application.Errors;
using IssueTracker.Application.Repositories;
using IssueTracker.Shared;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IssueTracker.Infrastructure.Persistence;

public sealed class UnitOfWork(
    AppDbContext dbContext) : IUnitOfWork
{
    private const string EmailUniqueConstraint = "users_email_key";
    private const string ProjectKeyUniqueConstraint = "projects_key_key";

    public async Task<Result<int, Error>> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            return await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
                  {
                      SqlState: PostgresErrorCodes.UniqueViolation,
                      ConstraintName: EmailUniqueConstraint
                  })
        {
            return AuthErrors.EmailAlreadyExists();
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
                  {
                      SqlState: PostgresErrorCodes.UniqueViolation,
                      ConstraintName: ProjectKeyUniqueConstraint
                  })
        {
            return CommonErrors.Conflict("project.key.already.exists", "Проект с таким ключом уже существует", "key");
        }
    }

    public async Task<IApplicationTransaction> BeginTransactionAsync(
        CancellationToken cancellationToken)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        return new EfApplicationTransaction(transaction);
    }
}
