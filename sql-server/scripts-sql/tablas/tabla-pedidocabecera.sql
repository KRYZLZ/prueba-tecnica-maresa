SET ANSI_NULLS ON;
GO

SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE PedidoCabecera (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  ClienteId INT NOT NULL,
  FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
  Total DECIMAL(18,2) NOT NULL CONSTRAINT DF_PedidoCabecera_Total DEFAULT 0,
  Usuario NVARCHAR(100) NOT NULL,
  CONSTRAINT CK_PedidoCabecera_ClienteId_Positive CHECK (ClienteId > 0),
  CONSTRAINT CK_PedidoCabecera_Total_NonNegative CHECK (Total >= 0),
  CONSTRAINT CK_PedidoCabecera_Usuario_NotEmpty CHECK (LEN(LTRIM(RTRIM(Usuario))) > 0)
);

GO

CREATE INDEX IX_PedidoCabecera_ClienteId_FechaCreacion
ON PedidoCabecera (ClienteId, FechaCreacion);

GO
