CREATE PROCEDURE dbo.TipoPago_Upd_sp  
  @iId int,  
  @vsDescripcion varchar (50) 
AS
UPDATE TipoPago
SET	Descripcion = @vsDescripcion
WHERE Id = @iId
