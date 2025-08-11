

CREATE PROC [dbo].[Envio_DRM_Aprobador_Notificacion_Upd_sp] 
    @Id int,
    @FechaEnvio datetime
AS 

BEGIN
	UPDATE [dbo].[Envio_DRM_Aprobador_Notificacion]
	SET    [FechaEnvio] = @FechaEnvio, [Enviado] = 1
	WHERE  [Id] = @Id

END 
