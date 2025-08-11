CREATE PROC [dbo].[Envio_DRM_Destinatario_Notificacion_Ins_sp] 
	@IdDestinatario int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_DRM_Destinatario_Notificacion] ([IdDestinatario], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @IdDestinatario, @Enviado, @email, @FechaAlta, @FechaEnvio
	
