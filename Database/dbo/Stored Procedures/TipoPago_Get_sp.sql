CREATE PROCEDURE dbo.TipoPago_Get_sp 
  @iId int 
AS
SELECT * FROM TipoPago
WHERE Id = @iId
