CREATE PROCEDURE [dbo].[Envio_DRM_Usuario_CredencialesEnviadas_sp]
        @username varchar(200)
AS 
        UPDATE  [dbo].[Envio_DRM_Usuario]
        SET     CredencialesEnviadas=1
        WHERE   UserName = @username
