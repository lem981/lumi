CREATE PROCEDURE Envio_Usuario_Del_sp
@UsuarioID INT
AS

DELETE FROM [dbo].[Envio_Usuario]
      WHERE UsuarioID = @UsuarioID

