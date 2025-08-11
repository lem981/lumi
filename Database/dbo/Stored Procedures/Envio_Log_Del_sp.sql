
CREATE PROC [dbo].[Envio_Log_Del_sp] 
    @NombreUsuario varchar(50),
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_Log]
	WHERE  [NombreUsuario] = @NombreUsuario
	       AND [IdEnvio] = @IdEnvio
