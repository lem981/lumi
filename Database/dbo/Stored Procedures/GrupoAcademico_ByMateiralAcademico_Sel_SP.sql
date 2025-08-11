CREATE PROCEDURE [dbo].[GrupoAcademico_ByMateiralAcademico_Sel_SP]
        @MaterialAcademicoId INT
AS 
        SELECT  GA.*
        FROM    grupoAcademico GA
                INNER JOIN MaterialAcademico_GrupoAcademico MAGA
                ON GA.id = MAGA.Id_GrupoAcademico
        WHERE   MAGA.Id_MaterialAcademico = @MaterialAcademicoId
