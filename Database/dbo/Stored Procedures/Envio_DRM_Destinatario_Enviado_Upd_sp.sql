CREATE PROC [dbo].[Envio_DRM_Destinatario_Enviado_Upd_sp] 
    @IdDestinatario INT,
	@Enviado bit
AS 
	BEGIN
		UPDATE [dbo].[Envio_DRM_Destinatario]
		SET Enviado = @Enviado
		WHERE IdDestinatario = @IdDestinatario
	END