CREATE PROCEDURE dbo.TipoPago_Del_sp  
  @iId int 
AS
DELETE TipoPago
WHERE Id = @iId
