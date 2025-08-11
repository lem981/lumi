
CREATE PROC [dbo].[Envio_Secretaria_Notificacion_Ins_sp] 
	@NombreAD VARCHAR(100),
    @IdEnvio int,
	@Comentario varchar(500),
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_Secretaria_Notificacion] ([NombreAD], [IdEnvio],[Comentario], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @NombreAD, @IdEnvio,@Comentario, @Enviado, @email, @FechaAlta, @FechaEnvio
