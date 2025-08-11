CREATE PROCEDURE dbo.TipoPago_Ins_sp  
  @vsDescripcion varchar (50)
AS
INSERT INTO TipoPago(Descripcion)
VALUES
(@vsDescripcion)
SELECT @@IDENTITY
