
CREATE PROCEDURE [dbo].[TipoDocumento_Ins_sp]
@iId INT , @vsNombre VARCHAR(50), @AcronimoActiveDirectory VARCHAR(50)
AS 
	INSERT  INTO TipoDocumento ( Id, Nombre,AcronimoActiveDirectory )
    VALUES  ( @iId, @vsNombre,@AcronimoActiveDirectory )
