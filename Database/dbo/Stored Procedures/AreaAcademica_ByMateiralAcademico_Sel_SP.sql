CREATE PROCEDURE [dbo].[AreaAcademica_ByMateiralAcademico_Sel_SP]
        @MaterialAcademicoId INT
AS 
        SELECT  AA.*
        FROM    areaAcademica AA
                INNER JOIN MaterialAcademico_AreaAcademica MAAA
                ON AA.id = MAAA.Id_AreaAcademica
        WHERE   MAAA.Id_MaterialAcademico = @MaterialAcademicoId
