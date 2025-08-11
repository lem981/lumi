
CREATE PROC [dbo].[Envio_Get_FiltrosFrontEndEnCalidad_sp]
    @ADNickName varchar(200),
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int
AS 
	SELECT  [Materia], [Modulo], [Programa], [IdEstado],  IdPrograma, IdModulo, IdMateria, Envio.Edicion
	FROM   [dbo].[Envio] INNER JOIN Envio_destinatario ON  Envio.IdEnvio = Envio_destinatario.IdEnvio
	WHERE  [ADNickName] = @ADNickName 
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL) 
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL) 
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL OR [IdMateria] = -1) 
	AND envio.IdEstado in (2,3,4,7,8,9,10) --Estado aprobación solicitada y pre aprobación solicitada