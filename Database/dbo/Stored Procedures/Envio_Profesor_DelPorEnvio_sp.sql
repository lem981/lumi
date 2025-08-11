CREATE PROC [dbo].[Envio_Profesor_DelPorEnvio_sp] 
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_Profesor]
	WHERE  [IdEnvio] = @IdEnvio

