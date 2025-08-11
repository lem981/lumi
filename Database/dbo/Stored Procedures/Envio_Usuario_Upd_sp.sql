
CREATE PROC [Envio_Usuario_Upd_sp] 
    @ADNickName varchar(200),
    @CredencialesEnviadas bit
AS 
	UPDATE [Envio_Usuario] SET [CredencialesEnviadas] = @CredencialesEnviadas
		WHERE ADNickName = @ADNickName
	
	

