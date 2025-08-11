CREATE PROC [dbo].[Envio_DRM_Destinatario_Notificacion_Del_sp] 
    @Id int
AS 
	DELETE
	FROM   [dbo].[Envio_DRM_Destinatario_Notificacion]
	WHERE  [Id] = @Id
	
