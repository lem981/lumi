-- Batch submitted through debugger: 1.sql|149|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Get_Envios_sp] 
	@IdEnvio int,
	@IdEstado int,
	@IdEstado2 int,
	@UsuarioSecretaria varchar(200),
    @FechaDesde datetime,
    @Descripcion varchar(200)
AS 
	SELECT [IdEnvio], [Descripcion], [FechaCreacion], [IdEstado], [FechaEstado],  MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd, UsuarioModificacion,-1 as 'EstadoAnterior',[VersionCarpeta], [CampusVirtual], [Copias] ,[FechaCaducidad], [PesoZip], e.isPublishing
	FROM   [dbo].[Envio_DRM] e
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	AND (([IdEstado] = @IdEstado OR [IdEstado] = @IdEstado2) OR @IdEstado IS NULL)
	AND ([UsuarioSecretaria] = @UsuarioSecretaria OR @UsuarioSecretaria IS NULL)
	AND ([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)
	AND ([Descripcion] LIKE '%' + @Descripcion + '%' OR @Descripcion IS NULL)	
	

