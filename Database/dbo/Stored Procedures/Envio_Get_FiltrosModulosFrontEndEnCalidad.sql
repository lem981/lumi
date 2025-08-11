CREATE  PROC [dbo].[Envio_Get_FiltrosModulosFrontEndEnCalidad]  
	@ADNickName varchar(200),
	@IdPrograma int
	
	
AS 

	SELECT  DISTINCT(IdModulo), [Modulo]
	FROM   [dbo].[Envio] 
	INNER JOIN Envio_destinatario ON  Envio.IdEnvio = Envio_destinatario.IdEnvio
	WHERE  [ADNickName] = @ADNickName 
	AND ([IdPrograma] = @IdPrograma)
	AND envio.IdEstado in (2,3,4,7,8,9,10) --Estado aprobación solicitada y pre aprobación solicitada
	AND Envio_destinatario.Activo = 1
	order by Modulo