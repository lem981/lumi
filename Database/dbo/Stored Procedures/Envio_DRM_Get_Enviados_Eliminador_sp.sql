CREATE PROC [dbo].[Envio_DRM_Get_Enviados_Eliminador_sp] 
    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion],[Descripcion],  [FechaEstado], MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior',el.Fecha AS 'FechaEnviado', [CampusVirtual], Copias, FechaCaducidad
	FROM   [dbo].[Envio_DRM] e
	INNER JOIN [dbo].[Envio_DRM_Estado_Log] el on e.IdEnvio = el.IdEnvio 
	WHERE e.IdEstado=7 AND el.IdEstadoNuevo=7
	
