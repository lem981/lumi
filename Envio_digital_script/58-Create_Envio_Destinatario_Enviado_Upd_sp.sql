CREATE PROC [dbo].[Envio_Destinatario_Enviado_Upd_sp] 
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdEnvio int,
	@Enviado bit
AS 
	BEGIN
		UPDATE [dbo].[Envio_Destinatario]
		SET Enviado = @Enviado
		WHERE TipoDocumento=@TipoDocumento AND Documento=@Documento AND [IdEnvio] = @IdEnvio	 
	END
GO