using Brasileirao.Application.Abstractions;
using Brasileirao.Infrastructure.Data;

namespace Brasileirao.Infrastructure.Repositories;

internal sealed class EfUnitOfWork(BrasileiraoDbContext context) : IUnitOfWork
{
    public async Task ExecuteAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await operation(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
