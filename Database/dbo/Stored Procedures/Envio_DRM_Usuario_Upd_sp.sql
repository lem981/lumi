CREATE PROC [dbo].[Envio_DRM_Usuario_Upd_sp] 
    @UsuarioID int,
    @Nombre varchar(200),
    @Apellido varchar(200),
    @SegundoNombre varchar(200),
    @CredencialesEnviadas bit
AS 
	UPDATE [Envio_DRM_Usuario] SET   [Nombre] = @Nombre, [SegundoNombre] = @SegundoNombre, [Apellido] = @Apellido, [CredencialesEnviadas] = @CredencialesEnviadas
		WHERE UsuarioID = @UsuarioID
	
	
