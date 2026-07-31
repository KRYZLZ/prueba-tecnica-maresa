SELECT
  p.Codigo,
  p.Nombre AS Producto,
  c.Nombre AS Categoria,
  b.Nombre AS Bodega,
  i.CantidadActual,
  i.StockMinimo,
  i.StockMaximo
  FROM Inventarios i
  INNER JOIN Productos p 
    ON i.ProductoId = p.Id 
  INNER JOIN Categorias c 
    ON p.CategoriaId = c.Id 
  INNER JOIN Bodegas b 
    ON i.BodegaId = b.Id;

GO 
