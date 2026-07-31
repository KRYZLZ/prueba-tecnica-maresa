namespace ServicioPedidos.Domain.Entities;

public sealed class PedidoCabecera
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public decimal Total { get; set; }
    public string Usuario { get; set; } = string.Empty;

    public ICollection<PedidoDetalle> Detalles { get; set; } = [];
    public ICollection<LogAuditoria> LogsAuditoria { get; set; } = [];
}
