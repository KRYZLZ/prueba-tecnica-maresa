namespace ServicioPedidos.Application.Features.Pedidos;

public sealed record RegisterPedidoCommand(int ClienteId, string Usuario, IReadOnlyCollection<RegisterPedidoItem>? Items);

public sealed record RegisterPedidoItem(int ProductoId, int Cantidad, decimal Precio);

public sealed record RegisterPedidoResult(int PedidoId, decimal Total, int ItemsCount);
