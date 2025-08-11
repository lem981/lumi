CREATE PROC [dbo].[Envio_Get_Programa_sp] 
    @IdPrograma int,
	@IdModulo int
AS 
	
	SELECT e.[IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion,VersionCarpeta,-1 as 'EstadoAnterior', [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
	FROM   [dbo].[Envio] e
	WHERE 
	([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL) 
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL) 
			
			
	