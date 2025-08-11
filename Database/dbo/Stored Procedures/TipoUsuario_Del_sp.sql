CREATE PROCEDURE dbo.TipoUsuario_Del_sp  
  @iId int 
AS
DELETE TipoUsuario WHERE Id = @iId
