CREATE PROCEDURE dbo.HistoriaUsuario_Upd_sp  
  @siHistoriaUsuario_Id smallint ,  
  @iUsuario_Id int ,  
  @vsHistoriaUsuario_Password varchar (200),  
  @dtHistoriaUsuario_FechaCreacion datetime 
AS
UPDATE HistoriaUsuario
SET
	Usuario_Id = @iUsuario_Id,
	HistoriaUsuario_Password = @vsHistoriaUsuario_Password,
	HistoriaUsuario_FechaCreacion = @dtHistoriaUsuario_FechaCreacion
WHERE HistoriaUsuario_Id = @siHistoriaUsuario_Id
