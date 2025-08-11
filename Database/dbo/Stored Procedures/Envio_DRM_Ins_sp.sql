-- Batch submitted through debugger: 1.sql|75|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql
CREATE PROC [dbo].[Envio_DRM_Ins_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
    @IdEstado int,
    @FechaEstado datetime,
	@MotivoUltimoRechazo varchar(8000),
	@UsuarioCreacion varchar(200),
	@UsuarioSecretaria varchar(200),
	@LinkFrontEnd varchar(200),
	@VersionCarpeta int,
	@CampusVirtual bit,
	@Descripcion varchar(200),
	@Copias int,
	@FechaCaducidad datetime,
	@PesoZip BIGINT,
	@isPublishing int
AS 
	INSERT INTO [dbo].[Envio_DRM] ([FechaCreacion],[Descripcion],[IdEstado], [FechaEstado], [MotivoUltimoRechazo], [UsuarioCreacion], [UsuarioSecretaria],[LinkFrontEnd],[VersionCarpeta],[CampusVirtual],[Copias],[FechaCaducidad],[PesoZip], [isPublishing])
	SELECT @FechaCreacion,  @Descripcion, @IdEstado, @FechaEstado,  @MotivoUltimoRechazo, @UsuarioCreacion, @UsuarioSecretaria, @LinkFrontEnd,@VersionCarpeta, @CampusVirtual, @Copias, @FechaCaducidad,@PesoZip, @isPublishing
	
	SELECT SCOPE_IDENTITY()

