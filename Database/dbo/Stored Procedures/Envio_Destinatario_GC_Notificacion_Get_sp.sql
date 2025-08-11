
CREATE  PROC [dbo].[Envio_Destinatario_GC_Notificacion_Get_sp] 
    @Id INT
AS 
	SELECT dn.Id, dn.TipoDocumento,dn.Documento, dn.IdEnvio, dn.Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio , e.Programa, dn.BodyMail, e.CampusVirtual as CampusVirtual, e.UnicoModulo, ed.IdDestinatario
	FROM  [dbo].[Envio_Destinatario_GC_Notificacion] dn
	inner join  [dbo].[Envio_Destinatario] ed 
	on dn.TipoDocumento = ed.TipoDocumento and dn.Documento = ed.Documento and dn.IdEnvio = ed.IdEnvio
	left join Envio e on dn.IdEnvio = e.IdEnvio
	WHERE  ([Id] = @Id OR @Id IS NULL)
	AND dn.Enviado = 0 AND ed.Activo = 1
	
