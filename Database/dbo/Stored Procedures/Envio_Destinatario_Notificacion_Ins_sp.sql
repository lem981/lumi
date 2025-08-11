

CREATE PROC [dbo].[Envio_Destinatario_Notificacion_Ins_sp] 
	@TipoDocumento VARCHAR(10),
    @Documento VARCHAR(20),
    @IdEnvio int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_Destinatario_Notificacion] ([TipoDocumento],[Documento], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @TipoDocumento, @Documento, @IdEnvio, @Enviado, @email, @FechaAlta, @FechaEnvio
