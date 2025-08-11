CREATE PROCEDURE dbo.PedidoIAEPublishing_Get_sp  
  @iId int 
AS
SELECT * FROM PedidoIAEPublishing
WHERE Id = @iId
