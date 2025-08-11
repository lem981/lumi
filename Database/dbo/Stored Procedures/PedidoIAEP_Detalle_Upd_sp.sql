CREATE PROCEDURE dbo.PedidoIAEP_Detalle_Upd_sp  
  @iId int,  
  @iId_PedidoIAEPublishing int, 
  @iId_MaterialAcademico int,  
  @iCantidadImpresiones int,  
  @dtFechaVencimiento datetime,  
  @mPrecioUnitarioUSD money,  
  @mPrecioUnitarioPesos money,  
  @nsRelacionDRM_Analizar nchar (20)
AS
UPDATE PedidoIAEP_Detalle
SET
	Id_PedidoIAEPublishing = @iId_PedidoIAEPublishing,
	Id_MaterialAcademico = @iId_MaterialAcademico,
	CantidadImpresiones = @iCantidadImpresiones,
	FechaVencimiento = @dtFechaVencimiento,
	PrecioUnitarioUSD = @mPrecioUnitarioUSD,
	PrecioUnitarioPesos = @mPrecioUnitarioPesos,
	RelacionDRM_Analizar = @nsRelacionDRM_Analizar
WHERE Id = @iId
