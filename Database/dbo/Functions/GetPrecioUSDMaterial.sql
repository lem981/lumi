CREATE FUNCTION dbo.GetPrecioUSDMaterial
(@idMaterialAcademico int, @idUsuarioIAE int)

RETURNS DECIMAL(18,2)
AS
BEGIN

DECLARE @result DECIMAL(18,2)
DECLARE @idTipoUsuario INT

SET @idTipoUsuario = (SELECT id_TipoUsuario FROM usuarioIAEPublishing WHERE usuario_id = @idUsuarioIae)

SET @result = (SELECT 	
				cast(round(case when MALP.Porcentaje is not null then (lp.PrecioUsd - ((lp.PrecioUsd/100)*MALP.Porcentaje))
				else lp.PrecioUsd end ,2) as decimal(18,2)) PrecioUSD_Final	
		
				FROM MaterialAcademico MA
				INNER JOIN TipoMaterial_ListaPrecio Lp on  Ma.Id_TipoMaterial = Lp.id_TipoMaterial	
				INNER JOIN TipoUsuario Tu on Lp.id_TipoUsuario = Tu.id 	
				LEFT  JOIN MaterialAcademico_ListaPrecio MALP on Ma.id = MALP.id_MaterialAcademico 
													 and MALP.id_TipoUsuario = @idTipoUsuario
				WHERE MA.id = @idmaterialAcademico
				AND ((@idTipoUsuario is null and  Tu.isPrecioDefault = 1)
				or (@idTipoUsuario is not null and  Tu.id = @idTipoUsuario)))

RETURN @result
END
