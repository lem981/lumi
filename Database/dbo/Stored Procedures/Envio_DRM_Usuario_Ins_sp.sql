CREATE PROC [dbo].[Envio_DRM_Usuario_Ins_sp] 
    @Username varchar(200),
    @Email varchar(200),
    @Nombre varchar(200),
    @Apellido varchar(200),
    @SegundoNombre varchar(200),
    @Password varchar(200),
    @CredencialesEnviadas bit
AS 
	INSERT INTO [dbo].[Envio_DRM_Usuario] ([UserName], [Email], [Nombre], [SegundoNombre], [Apellido], [Password],[CredencialesEnviadas])
	SELECT @Username, @Email, @Nombre, @SegundoNombre, @Apellido, @Password, @CredencialesEnviadas 
	
	SELECT SCOPE_IDENTITY()	  


