CREATE PROC [dbo].[Envio_DRM_Usuario_GetById_sp] 
    @usuarioid int
AS 
	SELECT *
	FROM   [dbo].[Envio_DRM_Usuario] 
	WHERE  ([UsuarioID] = @usuarioid )    


