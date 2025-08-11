        
   CREATE PROC [dbo].[Envio_Usuario_Get_sp] 
    @ADNickName varchar(200)
AS 
	SELECT *   
	FROM   [dbo].[Envio_Usuario] 
	WHERE  ([ADNickName] = @ADNickName OR @ADNickName IS NULL)    
