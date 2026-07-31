using Microsoft.EntityFrameworkCore;
using ServicioPedidos.Application.Interfaces;
using ServicioPedidos.Domain.Entities;

namespace ServicioPedidos.Infrastructure.Persistence;

public sealed class PedidosDbContext(DbContextOptions<PedidosDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<PedidoCabecera> PedidosCabecera => Set<PedidoCabecera>();
    public DbSet<PedidoDetalle> PedidosDetalle => Set<PedidoDetalle>();
    public DbSet<LogAuditoria> LogsAuditoria => Set<LogAuditoria>();

    IQueryable<PedidoCabecera> IApplicationDbContext.PedidosCabecera => PedidosCabecera;
    IQueryable<PedidoDetalle> IApplicationDbContext.PedidosDetalle => PedidosDetalle;
    IQueryable<LogAuditoria> IApplicationDbContext.LogsAuditoria => LogsAuditoria;

    public async Task AddPedidoCabeceraAsync(PedidoCabecera pedidoCabecera, CancellationToken cancellationToken = default) =>
        await PedidosCabecera.AddAsync(pedidoCabecera, cancellationToken);

    public async Task AddPedidoDetalleAsync(PedidoDetalle pedidoDetalle, CancellationToken cancellationToken = default) =>
        await PedidosDetalle.AddAsync(pedidoDetalle, cancellationToken);

    public async Task AddLogAuditoriaAsync(LogAuditoria logAuditoria, CancellationToken cancellationToken = default) =>
        await LogsAuditoria.AddAsync(logAuditoria, cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PedidoCabecera>(entity =>
        {
            entity.ToTable("PedidoCabecera", table =>
            {
                table.HasCheckConstraint("CK_PedidoCabecera_ClienteId_Positive", "[ClienteId] > 0");
                table.HasCheckConstraint("CK_PedidoCabecera_Total_NonNegative", "[Total] >= 0");
                table.HasCheckConstraint("CK_PedidoCabecera_Usuario_NotEmpty", "LEN(LTRIM(RTRIM([Usuario]))) > 0");
            });

            entity.HasKey(pedido => pedido.Id);

            entity.Property(pedido => pedido.Id)
                .ValueGeneratedOnAdd();

            entity.Property(pedido => pedido.FechaCreacion)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            entity.Property(pedido => pedido.Total)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m, "DF_PedidoCabecera_Total");

            entity.Property(pedido => pedido.Usuario)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(pedido => new { pedido.ClienteId, pedido.FechaCreacion })
                .HasDatabaseName("IX_PedidoCabecera_ClienteId_FechaCreacion");
        });

        modelBuilder.Entity<PedidoDetalle>(entity =>
        {
            entity.ToTable("PedidoDetalle", table =>
            {
                table.HasCheckConstraint("CK_PedidoDetalle_Cantidad_Positive", "[Cantidad] > 0");
                table.HasCheckConstraint("CK_PedidoDetalle_Precio_Positive", "[Precio] > 0");
                table.HasCheckConstraint("CK_PedidoDetalle_ProductoId_Positive", "[ProductoId] > 0");
            });

            entity.HasKey(detalle => detalle.Id);

            entity.Property(detalle => detalle.Id)
                .ValueGeneratedOnAdd();

            entity.Property(detalle => detalle.Precio)
                .HasColumnType("decimal(18,2)");

            entity.Property(detalle => detalle.Subtotal)
                .HasColumnType("decimal(18,2)")
                .HasComputedColumnSql("[Cantidad] * [Precio]", stored: true);

            entity.HasOne(detalle => detalle.Pedido)
                .WithMany(pedido => pedido.Detalles)
                .HasForeignKey(detalle => detalle.PedidoId)
                .HasConstraintName("FK_PedidoDetalle_PedidoCabecera");

            entity.HasIndex(detalle => detalle.PedidoId)
                .HasDatabaseName("IX_PedidoDetalle_PedidoId");

            entity.HasIndex(detalle => detalle.ProductoId)
                .HasDatabaseName("IX_PedidoDetalle_ProductoId");
        });

        modelBuilder.Entity<LogAuditoria>(entity =>
        {
            entity.ToTable("LogAuditoria", table =>
            {
                table.HasCheckConstraint("CK_LogAuditoria_Evento_NotEmpty", "LEN(LTRIM(RTRIM([Evento]))) > 0");
                table.HasCheckConstraint("CK_LogAuditoria_Usuario_NotEmpty", "[Usuario] IS NULL OR LEN(LTRIM(RTRIM([Usuario]))) > 0");
                table.HasCheckConstraint("CK_LogAuditoria_Entidad_NotEmpty", "LEN(LTRIM(RTRIM([Entidad]))) > 0");
            });

            entity.HasKey(log => log.Id);

            entity.Property(log => log.Id)
                .ValueGeneratedOnAdd();

            entity.Property(log => log.FechaCreacion)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSDATETIME()");

            entity.Property(log => log.Evento)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(log => log.Descripcion)
                .HasMaxLength(500);

            entity.Property(log => log.Usuario)
                .HasMaxLength(100);

            entity.Property(log => log.Entidad)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(log => log.Payload)
                .HasColumnType("nvarchar(max)");

            entity.Property(log => log.CorrelationId)
                .HasDefaultValueSql("NEWID()", "DF_LogAuditoria_CorrelationId");

            entity.HasOne(log => log.Pedido)
                .WithMany(pedido => pedido.LogsAuditoria)
                .HasForeignKey(log => log.PedidoId)
                .HasConstraintName("FK_LogAuditoria_PedidoCabecera");

            entity.HasIndex(log => log.FechaCreacion)
                .HasDatabaseName("IX_LogAuditoria_FechaCreacion");

            entity.HasIndex(log => log.CorrelationId)
                .HasDatabaseName("IX_LogAuditoria_CorrelationId");

            entity.HasIndex(log => log.PedidoId)
                .HasDatabaseName("IX_LogAuditoria_PedidoId");
        });
    }
}
