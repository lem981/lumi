CREATE PROCEDURE dbo.TipoCambio_Del_sp  
  @iId int 
AS
DELETE TipoCambio
WHERE Id = @iId
