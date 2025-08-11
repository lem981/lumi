-- Batch submitted through debugger: 1.sql|51|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Get_Id_sp] 
    
	@IdEstado int,
	@IdEstado2 int,
	@UsuarioSecretaria varchar(200),
    @FechaDesde datetime
AS 
	SELECT [IdEnvio],  [Descripcion],[FechaCreacion], [IdEstado], [FechaEstado] , MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd,UsuarioModificacion, -1 as 'EstadoAnterior',[VersionCarpeta], [CampusVirtual], [Copias] ,[FechaCaducidad], [PesoZip], [isPublishing]
	FROM   [dbo].[Envio_DRM] 
	WHERE  
	 (([IdEstado] = @IdEstado OR [IdEstado] = @IdEstado2) OR @IdEstado IS NULL)
	AND ([UsuarioSecretaria] = @UsuarioSecretaria OR @UsuarioSecretaria IS NULL)
	AND ([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)
	 

