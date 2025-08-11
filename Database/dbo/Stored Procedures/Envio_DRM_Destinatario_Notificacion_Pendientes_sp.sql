CREATE PROCEDURE [dbo].[Envio_DRM_Destinatario_Notificacion_Pendientes_sp] 
    @Id INT
    AS 
	SELECT dn.Id, e.IdEnvio, dn.Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio ,u.Nombre, u.UserName, d.IdDestinatario, e.CampusVirtual, d.IdUsuario, d.IdUsuarioPublishing
	FROM   [dbo].[Envio_DRM_Destinatario_Notificacion] dn 
	inner join [dbo].[Envio_DRM_Destinatario] d on dn.IdDestinatario = d.IdDestinatario 
	left join Envio_DRM e on d.IdEnvio = e.IdEnvio
	left JOIN dbo.Envio_DRM_Usuario u ON u.UsuarioID = d.IdUsuario
	WHERE ([Id] = @Id OR @Id IS NULL) 
	AND dn.Enviado = 0 and d.Activo = 1
	AND e.IdEstado = 7