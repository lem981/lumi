CREATE PROCEDURE [dbo].[Envio_Destinatario_Notificacion_Pendientes_sp] 
    @Id INT,
    @UsuarioCalidad varchar(200)

    AS 
	SELECT dn.Id, dn.TipoDocumento,dn.Documento, dn.IdEnvio,dn.Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio , e.Programa,e.Modulo,d.Nombre, d.ADNickName, d.IdDestinatario, e.CampusVirtual, e.UnicoModulo, e.UrlAulaVirtual, e.PasswordAulaVirtual, e.IdPrograma
	FROM   [dbo].[Envio_Destinatario_Notificacion] dn left join Envio e on dn.IdEnvio = e.IdEnvio
	inner join [dbo].[Envio_Destinatario] d on dn.Documento= d.Documento AND dn.IdEnvio=d.IdEnvio AND dn.TipoDocumento=d.TipoDocumento
	INNER JOIN dbo.Envio_Usuario u ON u.ADNickName = d.ADNickName
	WHERE ([Id] = @Id OR @Id IS NULL) 
	AND dn.Enviado = 0 and d.Activo = 1
	AND e.IdMateria < 0
	AND LOWER(d.ADNickName) <> @UsuarioCalidad
	AND e.IdEstado = 7
