
CREATE PROCEDURE [dbo].[TipoDocumento_Get_sp] 
@iId INT
AS 
	SELECT  * FROM    TipoDocumento WHERE   Id = @iId
