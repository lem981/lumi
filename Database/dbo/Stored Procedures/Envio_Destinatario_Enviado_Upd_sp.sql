
CREATE PROC [dbo].[Envio_Destinatario_Enviado_Upd_sp] 
    @IdDestinatario INT,
    @IdEnvio int,
	@Enviado bit
AS 
	BEGIN
		UPDATE [dbo].[Envio_Destinatario]
		SET Enviado = @Enviado
		WHERE IdDestinatario = @IdDestinatario AND [IdEnvio] = @IdEnvio	 
	END
