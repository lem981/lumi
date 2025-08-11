
CREATE PROC [dbo].[Envio_Usuario_Ins_sp] 
    @ADNickName varchar(200),
    @Password varchar(200),
    @CredencialesEnviadas bit
AS 
	INSERT INTO [dbo].[Envio_Usuario] ([ADNickName], [Password],[CredencialesEnviadas])
	SELECT @ADNickName, @Password, @CredencialesEnviadas 
	
	SELECT SCOPE_IDENTITY()	  

