
CREATE PROCEDURE [dbo].[PedidoIAEP_Detalle_Ins_sp]  
  @iId_PedidoIAEPublishing int,  
  @iId_MaterialAcademico int,  
  @iCantidadImpresiones int,  
  @dtFechaVencimiento datetime,  
  @mPrecioUnitarioUSD money,  
  @mPrecioUnitarioPesos money,  
  @nsRelacionDRM_Analizar nchar (20)
AS

DECLARE @idNew int
IF NOT EXISTS ( SELECT * FROM PedidoIAEP_Detalle 
			WHERE Id_PedidoIAEPublishing  = @iId_PedidoIAEPublishing 
			and id_MaterialAcademico = @iId_MaterialAcademico )
BEGIN	
	INSERT INTO PedidoIAEP_Detalle
	(
		Id_PedidoIAEPublishing,
		Id_MaterialAcademico,
		CantidadImpresiones,
		FechaVencimiento,
		PrecioUnitarioUSD,
		PrecioUnitarioPesos,
		RelacionDRM_Analizar
	)
	
	VALUES
	(
		@iId_PedidoIAEPublishing,
		@iId_MaterialAcademico,
		@iCantidadImpresiones,
		@dtFechaVencimiento,
		@mPrecioUnitarioUSD,
		@mPrecioUnitarioPesos,
		@nsRelacionDRM_Analizar
	)
	SET @idNew = @@IDENTITY
END
ELSE
BEGIN
	UPDATE PedidoIAEP_Detalle set CantidadImpresiones = @iCantidadImpresiones
	WHERE Id_PedidoIAEPublishing  = @iId_PedidoIAEPublishing 
			and id_MaterialAcademico = @iId_MaterialAcademico
	
	SET @idNew = ( select id from pedidoIAEP_Detalle WHERE Id_PedidoIAEPublishing  = @iId_PedidoIAEPublishing 
			and id_MaterialAcademico = @iId_MaterialAcademico)
END

UPDATE PedidoIAEPublishing set MontoTotalUSD = MT.pDolar, MontoTotalPesos = MT.pPesos
FROM
(
	SELECT id_PedidoIAEPublishing idp, SUM(PrecioUnitarioUSD *  CantidadImpresiones) pDolar, SUM(PrecioUnitarioPesos * CantidadImpresiones) pPesos 
	FROM PedidoIAEP_detalle 
	WHERE id_PedidoIAEPublishing = @iId_PedidoIAEPublishing
	GROUP BY id_PedidoIAEPublishing
) as MT
WHERE id = MT.idp

SELECT @idNew
