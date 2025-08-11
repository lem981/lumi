CREATE PROCEDURE [dbo].[TipoDocumentoByNombre_Get_sp] 
@Nombre varchar(50)
AS 
	SELECT  Id FROM    TipoDocumento WHERE   AcronimoActiveDirectory = @Nombre