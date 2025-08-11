CREATE PROCEDURE [dbo].[UsuarioIsExcento]
@IdDRM UNIQUEIDENTIFIER
AS
SELECT 
UP.ExcentoDoNotCopy isExcento
FROM Drm_Validacion DRM
INNER JOIN UsuarioIAEPublishing UP ON DRM.idUsuarioPublishing = UP.Usuario_id
INNER JOIN TipoUsuario TU ON UP.id_TipoUsuario = TU.id
WHERE DRM.idDRM = @idDRM





