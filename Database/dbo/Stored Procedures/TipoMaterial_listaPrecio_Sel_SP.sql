

CREATE PROCEDURE dbo.TipoMaterial_listaPrecio_Sel_SP
@TipoMaterial INT 
AS
SELECT @TipoMaterial idTipoMaterial, Tu.id idTipoUsuario, Tu.Descripcion, precio.PrecioUsd
FROM TipoUsuario tu
LEFT JOIN ( SELECT tu.id,lp.PrecioUSD  FROM TipoMaterial tm
			INNER JOIN  TipoMaterial_ListaPrecio lp ON tm.id = lp.id_TipoMaterial
			INNER JOIN TipoUsuario tu ON tu.id = lp.id_TipoUsuario
			WHERE tm.id = @tipoMaterial ) Precio ON precio.id = tu.id 

