CREATE PROC [dbo].[Envio_Del_sp] 
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio]
	WHERE  [IdEnvio] = @IdEnvio
