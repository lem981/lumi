CREATE PROC [dbo].[Envio_DRM_Destinatario_GetByUserName_sp] 
    @adNickName VARCHAR(200)
AS 
	SELECT TOP 1 
      [IdEnvio]
      ,[IdUsuarioPublishing]
      ,[Activo]
      ,[IdUsuario]
      ,[Enviado]
      ,[IdDestinatario]
      ,[ParaUso]
      ,[Institucion]
	FROM   [dbo].[Envio_DRM_Destinatario] d
	LEFT JOIN dbo.Envio_DRM_Usuario u ON d.IdUsuario = u.UsuarioID
	LEFT JOIN dbo.UsuarioIAEPublishing up ON d.IdUsuarioPublishing = up.Usuario_ID
	WHERE	  up.Usuario_Login = @adNickName OR u.UserName = @adNickName
	ORDER BY IdEnvio DESC
			
