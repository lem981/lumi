CREATE PROC [dbo].[Envio_Get_Activos_sp] 
    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior', [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
		FROM   [dbo].[Envio] e
				WHERE e.idEnvio in (SELECT eb.IdEnvio FROM dbo.Envio_Bloque eb
										inner join [dbo].Envio en on en.idEnvio = eb.idEnvio
										GROUP BY eb.IdEnvio
										HAVING MAX(convert(varchar, eb.Fecha, 111)) >= convert(varchar, getdate() -0, 111) 
									) 
		ORDER BY 
			(CASE WHEN e.IdLineaPrograma  = 1 THEN 1 ELSE 0 END)  --1: MASTER			
		ASC 
			
	
