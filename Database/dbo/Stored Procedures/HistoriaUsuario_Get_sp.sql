CREATE PROCEDURE dbo.HistoriaUsuario_Get_sp  
  @siHistoriaUsuario_Id smallint 
AS
SELECT * FROM HistoriaUsuario
WHERE HistoriaUsuario_Id = @siHistoriaUsuario_Id
