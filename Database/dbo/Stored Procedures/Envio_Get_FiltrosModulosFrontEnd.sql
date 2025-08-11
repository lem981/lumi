
CREATE  PROC [dbo].[Envio_Get_FiltrosModulosFrontEnd]  
	@ADNickName varchar(200),
	@IdPrograma int
	
	
AS 

	SELECT  DISTINCT(IdModulo), [Modulo]
	FROM   [dbo].[Envio] 
	INNER JOIN Envio_destinatario ON  Envio.IdEnvio = Envio_destinatario.IdEnvio
	WHERE  [ADNickName] = @ADNickName 
	AND ([IdPrograma] = @IdPrograma)
	AND envio.IdEstado = 7 -- estado enviado
	AND Envio_destinatario.Activo = 1
	order by Modulo
