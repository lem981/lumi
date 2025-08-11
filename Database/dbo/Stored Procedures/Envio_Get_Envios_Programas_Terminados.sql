CREATE PROCEDURE [dbo].[Envio_Get_Envios_Programas_Terminados]
AS

BEGIN	
	
	-- busca los Programas EMBAs y agarra el último periodo para validar que haya terminado el programa
	-- y que hayan pasado más de 3 meses de esa fecha
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior', [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
		FROM   [dbo].[Envio] e 
			INNER JOIN PAC_DB.dbo.Trace T ON t.IdExterno = CONVERT(VARCHAR(50), e.IdPrograma)
			INNER JOIN (SELECT MAX(Id) AS IdPeriodo, EdicionId, MAX(FechaFin) AS FechaFin FROM PAC_DB.dbo.PeriodosDeEdicion GROUP BY EdicionId
						HAVING COUNT(EdicionId) > 1) pe ON pe.IdPeriodo = T.IdInterno					
				WHERE T.Entidad = 'PeriodoEdicion' AND T.ServicioId = 0
										AND pe.FechaFin <=  getdate() -90
UNION
	-- busca el resto de los Programas que no son EMBAs y los suma a los resultados anteriores.
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior', [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual,PasswordAulaVirtual
		FROM   [dbo].[Envio] e 
			INNER JOIN PAC_DB.dbo.Trace T ON t.IdExterno = CONVERT(VARCHAR(50), e.IdPrograma)				
			INNER JOIN (SELECT MIN(Id) AS IdPeriodo, EdicionId, MIN(FechaFin) AS FechaFin FROM PAC_DB.dbo.PeriodosDeEdicion GROUP BY EdicionId
						HAVING COUNT(EdicionId) = 1) pe ON pe.IdPeriodo = T.IdInterno					
				WHERE T.Entidad = 'PeriodoEdicion' AND T.ServicioId = 0
										AND pe.FechaFin <=  getdate() -90
ORDER BY Edicion ASC, Programa ASC

END	
	
