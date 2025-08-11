CREATE PROCEDURE [dbo].[MaterialAcademicoRelacionado_Get_sp] @iId INT
AS 
        SELECT  Id ,
                Id_MaterialAcademicoPrincipal ,
                Id_MAterialAcademicoRelacion
        FROM    MaterialAcademicoRelacionado
        WHERE   Id = @iId
