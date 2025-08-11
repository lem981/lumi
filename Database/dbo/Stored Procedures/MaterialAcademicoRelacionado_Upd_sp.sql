CREATE PROCEDURE [dbo].[MaterialAcademicoRelacionado_Upd_sp]
        @iId INT ,
        @iId_MaterialAcademicoPrincipal INT ,
        @iId_MAterialAcademicoRelacion INT
AS 
        UPDATE  MaterialAcademicoRelacionado
        SET     Id_MaterialAcademicoPrincipal = @iId_MaterialAcademicoPrincipal ,
                Id_MAterialAcademicoRelacion = @iId_MAterialAcademicoRelacion
        WHERE   Id = @iId
