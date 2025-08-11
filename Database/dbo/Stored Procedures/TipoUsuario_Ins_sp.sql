CREATE PROCEDURE dbo.TipoUsuario_Ins_sp 
  @vsDescripcion varchar (50),  
  @bTipoUsuarioDefault bit ,  
  @bRequiereAprobacion bit ,  
  @bExcentoDoNotCopy bit ,  
  @bIsPrecioDefault bit 
AS
INSERT INTO TipoUsuario
(
	Descripcion,
	TipoUsuarioDefault,
	RequiereAprobacion,
	ExcentoDoNotCopy,
	IsPrecioDefault
)
VALUES
(
	@vsDescripcion,
	@bTipoUsuarioDefault,
	@bRequiereAprobacion,
	@bExcentoDoNotCopy,
	@bIsPrecioDefault
)
SELECT @@IDENTITY
