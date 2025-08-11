CREATE PROCEDURE [dbo].[DRM_validacio_Sel_Sp]
AS
SELECT drm.*, Up.usuario_login, up.usuario_Password, ma.Titulo
FROM DRM_validacion drm
left join usuarioIAEPublishing Up on DRM.idUsuarioPublishing = Up.Usuario_Id
left join materialAcademico ma on drm.idMaterialAcademico = ma.id
WHERE FechaLiminite >= GETDATE()