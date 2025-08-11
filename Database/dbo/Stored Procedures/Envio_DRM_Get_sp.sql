-- Batch submitted through debugger: 1.sql|67|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Get_sp] 
    @IdEnvio INT
AS 
	SELECT [IdEnvio], [Descripcion], [FechaCreacion], [IdEstado], [FechaEstado], MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,UsuarioModificacion, LinkFrontEnd ,[VersionCarpeta],(SELECT TOP 1 [IdEstadoViejo] FROM [dbo].[Envio_DRM_Estado_Log] WHERE ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) ORDER BY Fecha DESC) AS 'EstadoAnterior' , [CampusVirtual], [Copias] ,[FechaCaducidad], [PesoZip], [isPublishing]
	FROM   [dbo].[Envio_DRM] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	
