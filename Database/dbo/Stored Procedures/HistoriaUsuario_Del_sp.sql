CREATE PROCEDURE dbo.HistoriaUsuario_Del_sp  
  @siHistoriaUsuario_Id smallint 
AS
DELETE HistoriaUsuario
WHERE HistoriaUsuario_Id = @siHistoriaUsuario_Id
