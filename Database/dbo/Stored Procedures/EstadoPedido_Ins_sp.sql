CREATE PROCEDURE dbo.EstadoPedido_Ins_sp  
  @vsDescripcion varchar (50)
AS
INSERT INTO EstadoPedido (Descripcion)
VALUES
(@vsDescripcion)
SELECT @@IDENTITY
