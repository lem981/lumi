CREATE PROC [dbo].[Envio_Get_Finalizados_sp] 
@ArrayOfEnvios XML -- N'<ArrayOfEnvios><Envio><IdProgramaSiplac>2570</IdProgramaSiplac></Envio></ArrayOfEnvios>'    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior', [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
		FROM   [dbo].[Envio] e
				WHERE e.idEnvio in (SELECT eb.IdEnvio FROM dbo.Envio_Bloque eb
										inner join [dbo].Envio en on en.idEnvio = eb.idEnvio
										GROUP BY eb.IdEnvio
										HAVING MAX(convert(varchar, eb.Fecha, 111)) < convert(varchar, getdate(), 111) AND MAX(convert(varchar, eb.Fecha, 111)) >= convert(varchar, getdate() - 180, 111)
									) 
									AND e.IdPrograma IN (SELECT
					ParamValues.ITEM.value('IdProgramaSiplac[1]','INT') as IdProgramaSiplac FROM @ArrayOfEnvios.nodes('/ArrayOfEnvios/Envio') as ParamValues(ITEM))
	
	
	