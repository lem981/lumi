

CREATE PROCEDURE dbo.TipoMatetial_ListaPrecios_Save_SP
@IdTipoMaterial int,
@IdTipoUsuario int,
@PrecioUSD decimal(18,4)
AS
IF EXISTS ( SELECT * FROM TipoMaterial_ListaPrecio WHERE id_TipoMaterial = @IdTipoMaterial AND Id_TipoUsuario = @IdTipoUsuario)
BEGIN
	UPDATE TipoMaterial_ListaPrecio SET PrecioUSD = @PrecioUSD
	WHERE  id_TipoMaterial = @idTipoMaterial AND id_TipoUsuario = @IdTipoUsuario
END
ELSE
BEGIN
	INSERT INTO TipoMaterial_ListaPrecio		
	(id_TipoMaterial, Id_TipoUsuario, PrecioUsd)
	VALUES
	(@idTipoMaterial, @idTipoUsuario, @PrecioUSD)
END

