using IssueTracker.Application.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace IssueTracker.Infrastructure.Persistence;

internal sealed class EfApplicationTransaction(
    IDbContextTransaction transaction) : IApplicationTransaction
{
    public Task CommitAsync(CancellationToken cancellationToken)
    {
        return transaction.CommitAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return transaction.DisposeAsync();
    }
}