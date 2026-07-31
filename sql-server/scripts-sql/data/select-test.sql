SELECT
    p.Codigo,
    p.Nombre,
    b.Nombre AS Bodega,
    i.CantidadActual,
    i.StockMinimo
FROM Inventarios i
INNER JOIN Productos p
    ON p.Id = i.ProductoId
INNER JOIN Bodegas b
    ON b.Id = i.BodegaId
WHERE i.CantidadActual < i.StockMinimo;

GO
