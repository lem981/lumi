CREATE PROC [dbo].[Envio_DRM_Del_sp] 
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_DRM]
	WHERE  [IdEnvio] = @IdEnvio
	

