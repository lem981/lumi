CREATE PROCEDURE dbo.TipoUsuario_Upd_sp  
  @iId int ,  
  @vsDescripcion varchar (50),  
  @bTipoUsuarioDefault bit ,  
  @bRequiereAprobacion bit ,  
  @bExcentoDoNotCopy bit ,  
  @bIsPrecioDefault bit 
AS
UPDATE TipoUsuario
SET
	Descripcion = @vsDescripcion,
	TipoUsuarioDefault = @bTipoUsuarioDefault,
	RequiereAprobacion = @bRequiereAprobacion,
	ExcentoDoNotCopy = @bExcentoDoNotCopy,
	IsPrecioDefault = @bIsPrecioDefault
WHERE
	Id = @iId
