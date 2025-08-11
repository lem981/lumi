
CREATE PROCEDURE dbo.Notificaciones_Upd_OPN_Sp
@idMaterial INT
AS
UPDATE NOTIFICACIONES SET ActualizarOPN = 1
WHERE EXISTS (SELECT idDRM  FROM DRM_validacion drm	WHERE idMaterialAcademico = @idMaterial AND	drm.idDRM = Notificaciones.idDRM )
