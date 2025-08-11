
CREATE PROC [dbo].[Envio_DRM_Aprobador_Notificacion_Ins_sp] 
    @IdAprobador int,
    @IdEnvio int,
    @Enviado bit,
    @email varchar(200),
    @FechaAlta datetime,
    @FechaEnvio datetime
AS 
	INSERT INTO [dbo].[Envio_DRM_Aprobador_Notificacion] ([IdAprobador], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio])
	SELECT @IdAprobador, @IdEnvio, @Enviado, @email, @FechaAlta, @FechaEnvio

