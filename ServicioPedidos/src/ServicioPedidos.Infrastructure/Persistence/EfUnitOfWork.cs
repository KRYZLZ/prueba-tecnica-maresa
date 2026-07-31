using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServicioPedidos.Application.Interfaces;

namespace ServicioPedidos.Infrastructure.Persistence;

public sealed class EfUnitOfWork(PedidosDbContext dbContext, ILogger<EfUnitOfWork> logger) : IUnitOfWork
{
    public Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
    {
        return ExecuteInTransactionAsync(async ct =>
        {
            await operation(ct);
            return true;
        }, cancellationToken);
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken = default)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async ct =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

            try
            {
                logger.LogInformation("Starting order registration transaction.");

                var result = await operation(ct);
                await dbContext.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                logger.LogInformation("Order registration transaction committed successfully.");

                return result;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Order registration transaction failed. Rolling back changes.");
                await transaction.RollbackAsync(ct);
                throw;
            }
        }, cancellationToken);
    }
}
