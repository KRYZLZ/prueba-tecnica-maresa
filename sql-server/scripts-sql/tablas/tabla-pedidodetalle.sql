SET ANSI_NULLS ON;
GO

SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE PedidoDetalle (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  PedidoId INT NOT NULL,
  ProductoId INT NOT NULL,
  Cantidad INT NOT NULL,
  Precio DECIMAL(18,2) NOT NULL,
  Subtotal AS (Cantidad * Precio) PERSISTED,
  CONSTRAINT FK_PedidoDetalle_PedidoCabecera FOREIGN KEY (PedidoId) REFERENCES PedidoCabecera(Id),
  CONSTRAINT CK_PedidoDetalle_Cantidad_Positive CHECK (Cantidad > 0),
  CONSTRAINT CK_PedidoDetalle_Precio_Positive CHECK (Precio > 0),
  CONSTRAINT CK_PedidoDetalle_ProductoId_Positive CHECK (ProductoId > 0)
);

GO

CREATE INDEX IX_PedidoDetalle_PedidoId
ON PedidoDetalle (PedidoId);

GO

CREATE INDEX IX_PedidoDetalle_ProductoId
ON PedidoDetalle (ProductoId);

GO
