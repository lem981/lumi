CREATE PROCEDURE dbo.EstadoPedido_Upd_sp  
  @iId int,  
  @vsDescripcion varchar (50)
AS
UPDATE EstadoPedido
Set	Descripcion = @vsDescripcion
WHERE Id = @iId
