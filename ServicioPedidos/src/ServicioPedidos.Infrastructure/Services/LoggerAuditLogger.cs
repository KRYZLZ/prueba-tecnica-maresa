using Microsoft.Extensions.Logging;
using ServicioPedidos.Application.Interfaces;

namespace ServicioPedidos.Infrastructure.Services;

public sealed class LoggerAuditLogger(ILogger<LoggerAuditLogger> logger) : IAuditLogger
{
    public void LogOrderRegistrationStarted(int customerId, string user)
    {
        logger.LogInformation("Order registration started for customer {CustomerId} by user {User}.", customerId, user);
    }

    public void LogOrderRegistrationFailed(Exception exception, int? customerId, string? user)
    {
        logger.LogError(exception, "Order registration failed for customer {CustomerId} by user {User}.", customerId, user);
    }

    public void LogOrderRegistrationConfirmed(int orderId, int customerId, string user)
    {
        logger.LogInformation("Order registration confirmed for order {OrderId}, customer {CustomerId}, user {User}.", orderId, customerId, user);
    }
}
