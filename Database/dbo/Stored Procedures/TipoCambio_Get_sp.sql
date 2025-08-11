CREATE PROCEDURE dbo.TipoCambio_Get_sp  
  @iId int 
AS
SELECT * FROM TipoCambio
WHERE Id = @iId
