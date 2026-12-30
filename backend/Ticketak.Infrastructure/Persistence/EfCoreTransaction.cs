using Microsoft.EntityFrameworkCore.Storage;
using Ticketak.Application.Abstractions.Persistence;

namespace Ticketak.Infrastructure.Persistence;

internal sealed class EfCoreTransaction(
    IDbContextTransaction transaction) : ITransaction
{
    public Task CommitAsync(
        CancellationToken cancellationToken = default)
    {
        return transaction.CommitAsync(cancellationToken);
    }

    public Task RollbackAsync(
        CancellationToken cancellationToken = default)
    {
        return transaction.RollbackAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return transaction.DisposeAsync();
    }
}