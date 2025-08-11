
CREATE PROC [dbo].[Envio_DRM_Aprobador_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT [Id], [IdAprobador], [IdEnvio], [Enviado], [email], [FechaAlta], [FechaEnvio] 
	FROM   [dbo].[Envio_DRM_Aprobador_Notificacion] 
	WHERE  ([Id] = @Id OR @Id IS NULL) 
	AND Enviado = 0 
	

