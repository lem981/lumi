CREATE PROCEDURE [dbo].[MaterialAcademicoRelacionado_Ins_sp]
        @iId INT ,
        @iId_MaterialAcademicoPrincipal INT ,
        @iId_MAterialAcademicoRelacion INT
AS 
        INSERT  INTO MaterialAcademicoRelacionado
                ( Id ,
                  Id_MaterialAcademicoPrincipal ,
                  Id_MAterialAcademicoRelacion
                )
        VALUES  (
                  @iId ,
                  @iId_MaterialAcademicoPrincipal ,
                  @iId_MAterialAcademicoRelacion
                )
