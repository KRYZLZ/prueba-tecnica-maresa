using Microsoft.AspNetCore.Mvc;
using ServicioPedidos.Application.Features.Pedidos;

namespace ServicioPedidos.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public sealed class PedidosController(RegisterPedidoHandler handler) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RegisterPedidoResponse>> RegisterAsync(
        RegisterPedidoRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new RegisterPedidoCommand(
            request?.ClienteId ?? 0,
            request?.Usuario ?? string.Empty,
            request?.Items?.Select(item => new RegisterPedidoItem(item.ProductoId, item.Cantidad, item.Precio)).ToArray()),
            cancellationToken);

        return Created($"/api/pedidos/{result.PedidoId}", new RegisterPedidoResponse(
            result.PedidoId,
            result.Total,
            result.ItemsCount));
    }
}

public sealed record RegisterPedidoRequest(int ClienteId, string Usuario, IReadOnlyCollection<RegisterPedidoItemRequest>? Items);

public sealed record RegisterPedidoItemRequest(int ProductoId, int Cantidad, decimal Precio);

public sealed record RegisterPedidoResponse(int PedidoId, decimal Total, int ItemsCount);
