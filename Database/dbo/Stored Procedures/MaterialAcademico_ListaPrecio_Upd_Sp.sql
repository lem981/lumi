
CREATE PROCEDURE dbo.MaterialAcademico_ListaPrecio_Upd_Sp
@id INT, @idMaterialAcademico INT, @idTipoUsuario INT, @porcentaje DECIMAL(18,2)
AS
UPDATE MaterialAcademico_ListaPrecios
SET id_MaterialAcademico = @idMaterialAcademico,
id_TipoUsuario = @idTipoUsuario,
porcentaje = @porcentaje
where id = @id
