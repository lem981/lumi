
CREATE PROCEDURE [dbo].[TipoDocumento_Upd_sp]
@iId INT ,@vsNombre VARCHAR(50),@AcronimoActiveDirectory VARCHAR(50)
AS 
	UPDATE  TipoDocumento
	SET     Nombre = @vsNombre, AcronimoActiveDirectory = @AcronimoActiveDirectory
    WHERE   Id = @iId
