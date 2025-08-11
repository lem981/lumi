
CREATE PROCEDURE dbo.MaterialAcademico_ListaPrecios_Ins_Sp
@idMaterialAcademico INT, @idTipoUsuario INT, @porcentaje DECIMAL(18,2)
AS
INSERT INTO MaterialAcademico_ListaPrecio
(id_MaterialAcademico,id_TipoUsuario, Porcentaje)
VALUES
(@idMaterialAcademico, @idTipoUsuario, @porcentaje)

SELECT @@IDENTITY
