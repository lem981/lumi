-- Batch submitted through debugger: 1.sql|179|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql

CREATE PROC [dbo].[Envio_DRM_Get_EnviosUserName_sp] 
    @username VARCHAR(128)
AS 
	SELECT e.[IdEnvio], [Descripcion], [FechaCreacion], [IdEstado], [FechaEstado], MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,UsuarioModificacion, LinkFrontEnd ,[VersionCarpeta],(SELECT TOP 1 [IdEstadoViejo] FROM [dbo].[Envio_DRM_Estado_Log] WHERE ([IdEnvio] = ed.IdEnvio) ORDER BY Fecha DESC) AS 'EstadoAnterior' , [CampusVirtual], [Copias] ,[FechaCaducidad], [PesoZip], isPublishing
	FROM   [dbo].[Envio_DRM] e
	LEFT JOIN  dbo.Envio_DRM_Destinatario ed ON e.IdEnvio = ed.IdEnvio 
	LEFT JOIN  dbo.Envio_DRM_Usuario eu ON eu.UsuarioID = ed.IdUsuario 
	LEFT JOIN  dbo.UsuarioIAEPublishing up ON up.Usuario_ID = ed.IdUsuarioPublishing 
	WHERE  (eu.UserName = @username OR up.Usuario_Login = @username)
	GROUP BY e.IdEnvio, ed.IdEnvio,[Descripcion], [FechaCreacion], [IdEstado], [FechaEstado], MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,UsuarioModificacion, LinkFrontEnd ,[VersionCarpeta] , [CampusVirtual], [Copias] ,[FechaCaducidad], [PesoZip], isPublishing
	
											
