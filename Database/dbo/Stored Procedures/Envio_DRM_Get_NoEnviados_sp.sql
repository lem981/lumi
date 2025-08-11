-- Batch submitted through debugger: 1.sql|98|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Get_NoEnviados_sp] 
    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion],[Descripcion], [IdEstado], [FechaEstado] ,CampusVirtual,  MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior',el.Fecha AS 'FechaEnviado', Copias, FechaCaducidad, PesoZip, isPublishing
		FROM   [dbo].[Envio_DRM] e
			INNER JOIN dbo.Envio_DRM_Estado_Log el ON e.IdEnvio = el.IdEnvio
				WHERE  el.IdEstadoNuevo = 9


