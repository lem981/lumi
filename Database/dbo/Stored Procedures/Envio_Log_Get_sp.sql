CREATE PROC [dbo].[Envio_Log_Get_sp] 
    @NombreUsuario VARCHAR(50),
    @IdEnvio INT
AS 
	SELECT [NombreUsuario], [IdEnvio], [FechaAprobacion] 
	FROM   [dbo].[Envio_Log] 
	WHERE  ([NombreUsuario] = @NombreUsuario OR @NombreUsuario IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
