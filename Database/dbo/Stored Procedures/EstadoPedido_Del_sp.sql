CREATE PROCEDURE dbo.EstadoPedido_Del_sp  
  @iId int 
AS
DELETE EstadoPedido
WHERE Id = @iId
