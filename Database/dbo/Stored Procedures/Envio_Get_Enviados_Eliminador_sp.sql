CREATE PROC [dbo].[Envio_Get_Enviados_Eliminador_sp] 
    
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior',el.Fecha AS 'FechaEnviado', [CampusVirtual], [LinkOneDrive], [UnicoModulo], UrlAulaVirtual, PasswordAulaVirtual
	FROM   [dbo].[Envio] e
	INNER JOIN [dbo].[Envio_Estado_Log] el on e.IdEnvio=el.IdEnvio 
	WHERE e.IdEstado=7 AND el.IdEstadoNuevo=7