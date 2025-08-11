CREATE PROCEDURE dbo.PedidoIAEPublishing_Del_sp  
  @iId int 
AS
DELETE PedidoIAEPublishing
WHERE Id = @iId
