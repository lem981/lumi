CREATE PROCEDURE dbo.TipoUsuario_Get_sp  
  @iId int 
AS
SELECT
	*
FROM TipoUsuario
WHERE
	Id = @iId
