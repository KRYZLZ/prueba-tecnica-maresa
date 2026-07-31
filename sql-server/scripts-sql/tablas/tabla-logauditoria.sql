SET ANSI_NULLS ON;
GO

SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE LogAuditoria (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
  Evento NVARCHAR(150) NOT NULL,
  Descripcion NVARCHAR(500) NULL,
  PedidoId INT NULL,
  Usuario NVARCHAR(100) NULL,
  Entidad NVARCHAR(100) NOT NULL,
  EntidadId INT NULL,
  Payload NVARCHAR(MAX) NULL,
  CorrelationId UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LogAuditoria_CorrelationId DEFAULT NEWID(),
  CONSTRAINT FK_LogAuditoria_PedidoCabecera FOREIGN KEY (PedidoId) REFERENCES PedidoCabecera(Id),
  CONSTRAINT CK_LogAuditoria_Evento_NotEmpty CHECK (LEN(LTRIM(RTRIM(Evento))) > 0),
  CONSTRAINT CK_LogAuditoria_Usuario_NotEmpty CHECK (Usuario IS NULL OR LEN(LTRIM(RTRIM(Usuario))) > 0),
  CONSTRAINT CK_LogAuditoria_Entidad_NotEmpty CHECK (LEN(LTRIM(RTRIM(Entidad))) > 0)
);

GO

CREATE INDEX IX_LogAuditoria_FechaCreacion
ON LogAuditoria (FechaCreacion);

GO

CREATE INDEX IX_LogAuditoria_CorrelationId
ON LogAuditoria (CorrelationId);

GO

CREATE INDEX IX_LogAuditoria_PedidoId
ON LogAuditoria (PedidoId);

GO
