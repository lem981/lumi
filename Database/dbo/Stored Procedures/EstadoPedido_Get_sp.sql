CREATE PROCEDURE dbo.EstadoPedido_Get_sp  
  @iId int 
AS
SELECT * FROM EstadoPedido
WHERE Id = @iId
