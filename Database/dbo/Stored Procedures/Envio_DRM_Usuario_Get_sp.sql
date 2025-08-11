CREATE PROC [dbo].[Envio_DRM_Usuario_Get_sp] 
    @username varchar(200)
AS 
	SELECT *   
	FROM   [dbo].[Envio_DRM_Usuario] 
	WHERE  ([UserName] = @username OR @username IS NULL)    


