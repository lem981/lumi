CREATE PROCEDURE dbo.HistoriaUsuario_Ins_sp  
  @iUsuario_Id int ,  
  @vsHistoriaUsuario_Password varchar (200),  
  @dtHistoriaUsuario_FechaCreacion datetime
AS
INSERT INTO HistoriaUsuario
(
	Usuario_Id,
	HistoriaUsuario_Password,
	HistoriaUsuario_FechaCreacion
)
VALUES
(
	@iUsuario_Id,
	@vsHistoriaUsuario_Password,
	@dtHistoriaUsuario_FechaCreacion
)
SELECT @@IDENTITY
