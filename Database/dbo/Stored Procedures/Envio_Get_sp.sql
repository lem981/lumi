CREATE PROC [dbo].[Envio_Get_sp] 
    @IdEnvio INT
AS 
	SELECT [IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado] , LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,UsuarioModificacion, LinkFrontEnd ,[VersionCarpeta],(SELECT TOP 1 [IdEstadoViejo] FROM [dbo].[Envio_Estado_Log] WHERE ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) ORDER BY Fecha DESC) AS 'EstadoAnterior' , [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
	FROM   [dbo].[Envio] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
