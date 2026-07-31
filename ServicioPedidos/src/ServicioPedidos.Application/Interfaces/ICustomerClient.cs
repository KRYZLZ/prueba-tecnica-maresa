namespace ServicioPedidos.Application.Interfaces;

public interface ICustomerClient
{
    Task<bool> ExistsAsync(int customerId, CancellationToken cancellationToken = default);
}
