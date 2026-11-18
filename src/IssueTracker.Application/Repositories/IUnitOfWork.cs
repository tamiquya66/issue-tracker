using IssueTracker.Shared;
using CSharpFunctionalExtensions;

namespace IssueTracker.Application.Repositories;

public interface IUnitOfWork
{
    Task<Result<int, Error>> SaveChangesAsync(CancellationToken cancellationToken);

    Task<IApplicationTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}