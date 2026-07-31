namespace ServicioPedidos.Application.Interfaces;

public interface IAuditLogger
{
    void LogOrderRegistrationStarted(int customerId, string user);
    void LogOrderRegistrationFailed(Exception exception, int? customerId, string? user);
    void LogOrderRegistrationConfirmed(int orderId, int customerId, string user);
}
