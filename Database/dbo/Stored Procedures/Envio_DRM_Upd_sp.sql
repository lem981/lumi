-- Batch submitted through debugger: 1.sql|109|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Upd_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
    @IdEstado int,
    @FechaEstado datetime,
	@MotivoUltimoRechazo varchar(8000),
	@UsuarioCreacion varchar(200),
	@UsuarioSecretaria varchar(200),
	@LinkFrontEnd varchar(200),
	@UsuarioModificacion varchar(200),
	@VersionCarpeta int,
	@CampusVirtual bit,
	@Descripcion varchar(200),
	@Copias int,
	@FechaCaducidad datetime,
	@PesoZip BIGINT,
	@isPublishing int
	 
AS 
	UPDATE [dbo].[Envio_DRM]
	SET    [FechaCreacion] = @FechaCreacion, [Descripcion] = @Descripcion, [IdEstado] = @IdEstado, [FechaEstado] = @FechaEstado, [MotivoUltimoRechazo] = @MotivoUltimoRechazo, [UsuarioCreacion] = @UsuarioCreacion, [UsuarioSecretaria] = @UsuarioSecretaria, [LinkFrontEnd]=@LinkFrontEnd, 
		   [UsuarioModificacion]=@UsuarioModificacion, [VersionCarpeta]=@VersionCarpeta, [CampusVirtual]=@CampusVirtual, [Copias] = @Copias ,[FechaCaducidad] = @FechaCaducidad, [PesoZip] = @PesoZip, isPublishing = @isPublishing
	WHERE  [IdEnvio] = @IdEnvio		
	
	

