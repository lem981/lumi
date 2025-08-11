-- Batch submitted through debugger: 1.sql|40|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql

CREATE PROC [dbo].[Envio_DRM_Destinatario_Get_sp] 
    @IdDestinatario INT,
    @IdEnvio INT
AS 
	SELECT [IdEnvio],  [Activo], Enviado, IdDestinatario, IdUsuario, IdUsuarioPublishing, ParaUso, Institucion
	FROM   [dbo].[Envio_DRM_Destinatario] 
	WHERE  (IdDestinatario = @IdDestinatario OR @IdDestinatario IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	       
