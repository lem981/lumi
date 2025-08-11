CREATE PROCEDURE [dbo].[MaterialRelacion_Get_sp]
        @idMaterialAcademicoPrincipal INT
AS 
        SELECT  id_MaterialAcademicoPrincipal ,
                id_materialAcademicoRelacion ,
                TM.Descripcion TipoMaterial ,
                MA.Codigo ,
                MA.Titulo ,
                MR.id
        FROM    materialAcademicoRelacionado MR
                INNER JOIN MaterialAcademico MA
                ON MR.id_materialAcademicoRelacion = MA.id
                INNER JOIN TipoMaterial Tm
                ON MA.id_TipoMaterial = TM.id
        WHERE   id_MaterialAcademicoPrincipal = @idMaterialAcademicoPrincipal
