CREATE PROCEDURE [dbo].[Envio_DRM_Usuario_Del_sp]
@UsuarioID INT
AS
DELETE FROM [dbo].[Envio_DRM_Usuario]
      WHERE UsuarioID = @UsuarioID
      
