
CREATE PROCEDURE [dbo].[DRM_validar_Get_sp]
@idDRM UNIQUEIDENTIFIER
AS
SELECT drm.*, isnull(Up.usuario_login,Ucpgd.loggin)usuario_login, isnull(up.usuario_Password,' ')usuario_Password, Replace(isnull(ma.Titulo,dmd.descripcion),'.pdf','') Titulo

FROM DRM_validacion drm
left join usuarioIAEPublishing Up on DRM.idUsuarioPublishing = Up.Usuario_Id
left join materialAcademico ma on drm.idMaterialAcademico = ma.id
left join DRM_Manual_Documentos dmd on DRM.idDRMManual = dmd.id
left join Usuario_CPGD Ucpgd on drm.idUsuarioCPGD = Ucpgd.id
where idDRM = @idDRM
