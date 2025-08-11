-- Batch submitted through debugger: 1.sql|136|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Get_Enviados_sp] 
    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion],[Descripcion], [IdEstado], [FechaEstado] ,CampusVirtual,  MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior',el.Fecha AS 'FechaEnviado', Copias, FechaCaducidad, e.isPublishing
		FROM   [dbo].[Envio_DRM] e
			INNER JOIN dbo.Envio_DRM_Estado_Log el ON e.IdEnvio = el.IdEnvio
				WHERE e.idEnvio in (SELECT en.IdEnvio FROM [dbo].[Envio_DRM] en WHERE  en.IdEstado = 7
										GROUP BY en.IdEnvio
										HAVING MAX(convert(varchar, en.FechaCreacion, 111)) >= convert(varchar, getdate() -0, 111) 
									) AND el.IdEstadoNuevo = 7

