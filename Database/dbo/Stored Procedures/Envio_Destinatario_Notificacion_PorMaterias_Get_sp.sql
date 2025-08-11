CREATE PROC [dbo].[Envio_Destinatario_Notificacion_PorMaterias_Get_sp] 
    @Id INT,
	@UsuarioCalidad varchar(200)
AS 
SELECT dn.Id, dn.TipoDocumento,dn.Documento, dn.IdEnvio,dn.Enviado, dn.email, dn.FechaAlta, dn.FechaEnvio , e.Programa,e.Modulo,d.Nombre, d.ADNickName , d.IdDestinatario, (SELECT TOP 1 materia FROM dbo.Envio_Bloque WHERE IdEnvio=e.IdEnvio) AS Materia
	FROM   [dbo].[Envio_Destinatario_Notificacion] dn 
	left join Envio e on dn.IdEnvio = e.IdEnvio
	inner join [dbo].[Envio_Destinatario] d on dn.Documento= d.Documento AND dn.IdEnvio=d.IdEnvio AND dn.TipoDocumento=d.TipoDocumento 
	WHERE ([Id] = @Id OR @Id IS NULL) 
	AND dn.Enviado = 0 
	AND e.IdMateria > 0
	and d.Activo = 1
	AND LOWER(d.ADNickName) <> @UsuarioCalidad
	AND e.IdEstado = 7

