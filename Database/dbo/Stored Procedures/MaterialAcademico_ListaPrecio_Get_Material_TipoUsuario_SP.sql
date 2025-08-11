
CREATE PROCEDURE dbo.MaterialAcademico_ListaPrecio_Get_Material_TipoUsuario_SP
@idMaterialAcademico INT, @idTipoUsuario INT
AS
SELECT * FROM MaterialAcademico_ListaPrecio
WHERE (@idMaterialAcademico = 0 or (id_MaterialAcademico = @idMaterialAcademico))
AND (@idTipoUsuario = 0 or ( id_TipoUsuario = @idTipoUsuario ))
