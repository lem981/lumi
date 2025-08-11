CREATE PROCEDURE [dbo].[MaterialAcademicoRelacionado_Sel_sp]
AS 
        SELECT  Id ,
                Id_MaterialAcademicoPrincipal ,
                Id_MAterialAcademicoRelacion
        FROM    MaterialAcademicoRelacionado
