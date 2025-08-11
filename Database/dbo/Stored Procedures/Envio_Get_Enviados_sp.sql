CREATE PROC [dbo].[Envio_Get_Enviados_sp] 
    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] ,CampusVirtual, LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior',el.Fecha AS 'FechaEnviado', LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
		FROM   [dbo].[Envio] e
			INNER JOIN dbo.Envio_Estado_Log el ON e.IdEnvio = el.IdEnvio
				WHERE e.idEnvio in (SELECT eb.IdEnvio FROM dbo.Envio_Bloque eb
										inner join [dbo].Envio en on en.idEnvio = eb.idEnvio and en.IdEstado = 7
										GROUP BY eb.IdEnvio
										HAVING MAX(convert(varchar, eb.Fecha, 111)) >= convert(varchar, getdate() -0, 111) 
									) AND el.IdEstadoNuevo = 7
	
	
	
	