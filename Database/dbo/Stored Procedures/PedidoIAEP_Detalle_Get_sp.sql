CREATE PROCEDURE dbo.PedidoIAEP_Detalle_Get_sp  
  @iId int 
AS
SELECT * FROM PedidoIAEP_Detalle
WHERE Id = @iId
