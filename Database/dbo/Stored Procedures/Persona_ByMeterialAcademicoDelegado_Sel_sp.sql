CREATE PROCEDURE [dbo].[Persona_ByMeterialAcademicoDelegado_Sel_sp]
        @MaterialAcademicoId INT
AS 
        SELECT  P.*
        FROM    persona P
                INNER JOIN dbo.MaterialAcademico_PersonasDelegados PD
                ON P.id = PD.id_persona
        WHERE   PD.id_MaterialAcademico = @MaterialAcademicoId
