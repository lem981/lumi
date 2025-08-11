CREATE PROC [dbo].[Envio_DRM_Destinatario_Del_sp] 
    @IdDestinatario INT,
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_DRM_Destinatario]
	WHERE  [IdDestinatario] = @IdDestinatario
	       AND [IdEnvio] = @IdEnvio
	       
