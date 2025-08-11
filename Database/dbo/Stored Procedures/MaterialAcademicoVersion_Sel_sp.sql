CREATE PROCEDURE [dbo].[MaterialAcademicoVersion_Sel_sp]
        @idMaterialActual INT
AS 
        SELECT  *
        FROM    materialAcademico ma
        WHERE   EXISTS ( SELECT *
                         FROM   materialAcademico Mao
                         WHERE  mao.id = @idMaterialActual
                                AND ( ma.NumeroMaterial = Mao.numeroMaterial
                                      AND ma.version < Mao.version
                                    ) )
        ORDER BY ma.Version
