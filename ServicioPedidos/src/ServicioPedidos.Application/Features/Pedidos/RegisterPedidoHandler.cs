using System.Text.Json;
using ServicioPedidos.Application.Common;
using ServicioPedidos.Application.Interfaces;
using ServicioPedidos.Domain.Entities;

namespace ServicioPedidos.Application.Features.Pedidos;

public sealed class RegisterPedidoHandler(
    IApplicationDbContext dbContext,
    IUnitOfWork unitOfWork,
    ICustomerClient customerClient,
    IAuditLogger auditLogger)
{
    public async Task<RegisterPedidoResult> HandleAsync(RegisterPedidoCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            Validate(command);
            auditLogger.LogOrderRegistrationStarted(command.ClienteId, command.Usuario);

            var customerExists = await customerClient.ExistsAsync(command.ClienteId, cancellationToken);
            if (!customerExists)
            {
                throw new ValidationException($"Customer '{command.ClienteId}' does not exist.");
            }

            var items = command.Items!;

            var result = await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var total = items.Sum(item => item.Cantidad * item.Precio);
                var pedido = new PedidoCabecera
                {
                    ClienteId = command.ClienteId,
                    Usuario = command.Usuario.Trim(),
                    Total = total
                };

                foreach (var item in items)
                {
                    pedido.Detalles.Add(new PedidoDetalle
                    {
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        Precio = item.Precio
                    });
                }

                await dbContext.AddPedidoCabeceraAsync(pedido, ct);
                await dbContext.SaveChangesAsync(ct);

                await dbContext.AddLogAuditoriaAsync(new LogAuditoria
                {
                    Evento = "PedidoRegistrado",
                    Descripcion = "Order registration confirmed.",
                    PedidoId = pedido.Id,
                    Usuario = pedido.Usuario,
                    Entidad = nameof(PedidoCabecera),
                    EntidadId = pedido.Id,
                    Payload = JsonSerializer.Serialize(new
                    {
                        pedido.ClienteId,
                        pedido.Total,
                        ItemsCount = items.Count
                    })
                }, ct);

                return new RegisterPedidoResult(pedido.Id, total, items.Count);
            }, cancellationToken);

            auditLogger.LogOrderRegistrationConfirmed(result.PedidoId, command.ClienteId, command.Usuario);

            return result;
        }
        catch (Exception exception)
        {
            auditLogger.LogOrderRegistrationFailed(exception, command.ClienteId, command.Usuario);
            throw;
        }
    }

    private static void Validate(RegisterPedidoCommand command)
    {
        var errors = new Dictionary<string, string[]>();

        if (command.ClienteId <= 0)
        {
            errors[nameof(command.ClienteId)] = ["ClienteId must be greater than zero."];
        }

        if (string.IsNullOrWhiteSpace(command.Usuario))
        {
            errors[nameof(command.Usuario)] = ["Usuario is required."];
        }

        if (command.Items is null || command.Items.Count == 0)
        {
            errors[nameof(command.Items)] = ["At least one item is required."];
        }

        var index = 0;
        foreach (var item in command.Items ?? [])
        {
            if (item.ProductoId <= 0)
            {
                errors[$"Items[{index}].{nameof(item.ProductoId)}"] = ["ProductoId must be greater than zero."];
            }

            if (item.Cantidad <= 0)
            {
                errors[$"Items[{index}].{nameof(item.Cantidad)}"] = ["Cantidad must be greater than zero."];
            }

            if (item.Precio <= 0)
            {
                errors[$"Items[{index}].{nameof(item.Precio)}"] = ["Precio must be greater than zero."];
            }

            index++;
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Order request validation failed.", errors);
        }
    }
}
