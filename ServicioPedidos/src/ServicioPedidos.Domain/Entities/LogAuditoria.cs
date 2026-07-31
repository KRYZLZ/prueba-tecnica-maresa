namespace ServicioPedidos.Domain.Entities;

public sealed class LogAuditoria
{
    public int Id { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string Evento { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? PedidoId { get; set; }
    public string? Usuario { get; set; }
    public string Entidad { get; set; } = string.Empty;
    public int? EntidadId { get; set; }
    public string? Payload { get; set; }
    public Guid CorrelationId { get; set; }

    public PedidoCabecera? Pedido { get; set; }
}
