CREATE PROCEDURE [dbo].[PalabraClave_ByMeterialAcademico_Sel_sp]
        @MaterialAcademicoId INT
AS 
        SELECT  PC.*
        FROM    PalabraClave PC
                INNER JOIN dbo.MaterialAcademico_PalabraClave MAPC
                ON PC.id = MAPC.id_PalabraClave
        WHERE   MAPC.id_MaterialAcademico = @MaterialAcademicoId
