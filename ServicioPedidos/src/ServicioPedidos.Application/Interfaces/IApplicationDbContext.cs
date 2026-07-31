using ServicioPedidos.Domain.Entities;

namespace ServicioPedidos.Application.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<PedidoCabecera> PedidosCabecera { get; }
    IQueryable<PedidoDetalle> PedidosDetalle { get; }
    IQueryable<LogAuditoria> LogsAuditoria { get; }

    Task AddPedidoCabeceraAsync(PedidoCabecera pedidoCabecera, CancellationToken cancellationToken = default);
    Task AddPedidoDetalleAsync(PedidoDetalle pedidoDetalle, CancellationToken cancellationToken = default);
    Task AddLogAuditoriaAsync(LogAuditoria logAuditoria, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
